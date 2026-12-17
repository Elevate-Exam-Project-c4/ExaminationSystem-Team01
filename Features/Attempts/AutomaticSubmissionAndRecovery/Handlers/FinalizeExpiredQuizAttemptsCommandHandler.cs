using exam_system.Common.Audit;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class FinalizeExpiredQuizAttemptsCommandHandler(IGenericRepository<QuizAttempt> repository)
    : IRequestHandler<FinalizeExpiredQuizAttemptsCommand, RequestResponse<int>>
{
    public async Task<RequestResponse<int>> Handle(
        FinalizeExpiredQuizAttemptsCommand request, CancellationToken cancellationToken)
    {
        if (request.QuizId == Guid.Empty)
            return RequestResponse<int>.Fail(Error.Validation("Quiz.InvalidId", "QuizId is required."));

        var now = DateTime.UtcNow;
        var count = await AttemptFinalizationUpdate.ExecuteAsync(repository.GetAll()
            .Where(a => a.QuizId == request.QuizId && a.Status == AttemptStatus.InProgress && a.Deadline <= now),
            now, AuditActors.System, cancellationToken);
        return RequestResponse<int>.OK(count);
    }
}
