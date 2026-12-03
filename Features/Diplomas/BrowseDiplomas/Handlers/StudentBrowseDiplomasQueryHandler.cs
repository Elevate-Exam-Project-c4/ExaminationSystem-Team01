using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Handlers
{
    public class StudentBrowseDiplomasQueryHandler : IRequestHandler<StudentBrowseDiplomasQuery, RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>>
    {
        private readonly IGenericRepository<Diploma> _repository;
        private readonly ICurrentUserService _currentUser;

        public StudentBrowseDiplomasQueryHandler(IGenericRepository<Diploma> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>> Handle(StudentBrowseDiplomasQuery request, CancellationToken cancellationToken)
        {
            var result = _repository.GetAllAsNoTracking()
                .Where(d => d.Quizzes.Any(q => q.Status == QuizStatus.Published && !q.IsDeleted));

            var total = await result.CountAsync(cancellationToken);

            if (!Guid.TryParse(_currentUser.UserId, out var studentId))
                return RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var items = await result
            .OrderBy(d => d.Title).ThenBy(d => d.Id)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new StudentBrowseDiplomasDto
            {
                Id = d.Id,
                Title = d.Title,
                Description = d.Description,
                IsEnrolled = d.Enrollments.Any(e => e.StudentId == studentId && !e.IsDeleted),
                PublishedQuizzesCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published),
                AttemptedQuizzesCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published
                    && q.Attempts.Any(a => a.StudentId == studentId && a.Status != AttemptStatus.Submitted)),
                PassedCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published
                    && q.Attempts.Any(a => a.StudentId == studentId && a.Status != AttemptStatus.Submitted
                    && a.Passed == true))
            })
            .ToListAsync(cancellationToken);

            var paginatedResult = new PaginatedResult<StudentBrowseDiplomasDto>
            {
                Items = items,
                TotalCount = total,
                PageNumber = request.PageIndex,
                PageSize = request.PageSize
            };

            return RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>.OK(
                paginatedResult
            );
        }
    }
}
