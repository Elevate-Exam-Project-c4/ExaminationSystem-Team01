using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetStudentActiveAttempt.DTOs;
using exam_system.Features.Attempts.GetStudentActiveAttempt.Query;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetStudentActiveAttempt.Handlers
{
    public class GetStudentActiveAttemptQueryHandler : IRequestHandler<GetStudentActiveAttemptQuery, RequestResponse<ActiveAttemptDto?>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetStudentActiveAttemptQueryHandler(IGenericRepository<QuizAttempt> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<ActiveAttemptDto?>> Handle(GetStudentActiveAttemptQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<ActiveAttemptDto?>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var now = DateTime.UtcNow;
            var active = await _repository.GetAllAsNoTracking()
                .Where(a => a.StudentId == studentId && a.Status == AttemptStatus.InProgress && a.Deadline > now)
                .Select(a => new ActiveAttemptDto
                {
                    AttemptId = a.Id,
                    QuizId = a.QuizId,
                    Deadline = a.Deadline
                })
                .FirstOrDefaultAsync(cancellationToken);

            return RequestResponse<ActiveAttemptDto?>.OK(active);

        }
    }
}
