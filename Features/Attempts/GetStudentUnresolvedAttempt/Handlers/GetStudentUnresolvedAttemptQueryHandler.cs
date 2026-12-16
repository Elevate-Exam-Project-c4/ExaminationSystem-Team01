using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetStudentUnresolvedAttempt.DTO;
using exam_system.Features.Attempts.GetStudentUnresolvedAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetStudentUnresolvedAttempt.Handlers
{
    public class GetStudentUnresolvedAttemptQueryHandler : IRequestHandler<GetStudentUnresolvedAttemptQuery, RequestResponse<UnresolvedAttemptDto?>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetStudentUnresolvedAttemptQueryHandler(IGenericRepository<QuizAttempt> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<UnresolvedAttemptDto?>> Handle(GetStudentUnresolvedAttemptQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<UnresolvedAttemptDto?>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            // At most one in-progress attempt exists per student (filtered unique index).
            var attempt = await _repository.GetAllAsNoTracking()
                .Where(a => a.StudentId == studentId && a.Status == AttemptStatus.InProgress)
                .Select(a => new UnresolvedAttemptDto
                {
                    AttemptId = a.Id,
                    QuizId = a.QuizId,
                    Deadline = a.Deadline
                })
                .FirstOrDefaultAsync(cancellationToken);

            return RequestResponse<UnresolvedAttemptDto?>.OK(attempt);
        }
    }
}
