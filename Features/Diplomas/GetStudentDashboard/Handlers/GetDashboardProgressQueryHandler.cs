using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Handlers
{
    public class GetDashboardProgressQueryHandler : IRequestHandler<GetDashboardProgressQuery, RequestResponse<IReadOnlyList<EnrolledDiplomaProgressDto>>>
    {
        private readonly IGenericRepository<Diploma> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetDashboardProgressQueryHandler(IGenericRepository<Diploma> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<IReadOnlyList<EnrolledDiplomaProgressDto>>> Handle(GetDashboardProgressQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<IReadOnlyList<EnrolledDiplomaProgressDto>>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var finalized = new[] { AttemptStatus.Submitted, AttemptStatus.TimedOut };

            // Enrolled AND still visible to students (a diploma with no published quiz is hidden from them).
            var diplomas = await _repository.GetAllAsNoTracking()
                .Where(d => d.Enrollments.Any(e => e.StudentId == studentId && !e.IsDeleted)
                         && d.Quizzes.Any(q => q.Status == QuizStatus.Published && !q.IsDeleted))
                .OrderBy(d => d.Title).ThenBy(d => d.Id)
                .Select(d => new
                {
                    d.Id,
                    d.Title,
                    Quizzes = d.Quizzes
                        .Where(q => q.Status == QuizStatus.Published && !q.IsDeleted)
                        .OrderBy(q => q.StartDate).ThenBy(q => q.Title).ThenBy(q => q.Id)
                        .Select(q => new
                        {
                            q.Id,
                            q.Title,
                            BestScore = q.Attempts
                                .Where(a => a.StudentId == studentId && finalized.Contains(a.Status))
                                .Max(a => (decimal?)a.Score),
                            HasFinalized = q.Attempts
                                .Any(a => a.StudentId == studentId && finalized.Contains(a.Status)),
                            HasPassed = q.Attempts
                                .Any(a => a.StudentId == studentId && finalized.Contains(a.Status) && a.Passed == true)
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            // Counts come from the current published quizzes, so they follow publish/unpublish changes.
            var result = diplomas.Select(d =>
            {
                var published = d.Quizzes.Count;
                var attempted = d.Quizzes.Count(q => q.HasFinalized);
                var passed = d.Quizzes.Count(q => q.HasPassed);

                return new EnrolledDiplomaProgressDto
                {
                    DiplomaId = d.Id,
                    Title = d.Title,
                    PublishedQuizCount = published,
                    AttemptedCount = attempted,
                    PassedCount = passed,
                    IsComplete = published > 0 && passed == published,
                    Quizzes = d.Quizzes.Select(q => new QuizProgressDto
                    {
                        QuizId = q.Id,
                        Title = q.Title,
                        BestScore = q.BestScore,
                        IsPassed = q.HasPassed
                    }).ToList()
                };
            }).ToList();

            return RequestResponse<IReadOnlyList<EnrolledDiplomaProgressDto>>.OK(result);
        }
    }
}
