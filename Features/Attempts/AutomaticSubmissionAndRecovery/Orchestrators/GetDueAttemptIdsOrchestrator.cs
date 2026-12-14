using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;

public record GetDueAttemptIdsOrchestrator(DateTime UtcNow, int BatchSize, int MaxFailures) : IRequest<RequestResponse<IReadOnlyList<Guid>>>;

public class GetDueAttemptIdsOrchestratorHandler : IRequestHandler<GetDueAttemptIdsOrchestrator, RequestResponse<IReadOnlyList<Guid>>>
{
    private readonly IMediator _mediator;

    public GetDueAttemptIdsOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<IReadOnlyList<Guid>>> Handle( GetDueAttemptIdsOrchestrator request, CancellationToken cancellationToken)
    {
        var batchSize = request.BatchSize > 0 ? request.BatchSize : 1;

        var scheduled = await _mediator.Send(
            new GetDueScheduledAttemptIdsQuery(request.UtcNow, request.MaxFailures, batchSize), cancellationToken);

        if (!scheduled.Success)
        {
            return RequestResponse<IReadOnlyList<Guid>>.Fail([.. scheduled.Errors]);
        }

        var attemptIds = scheduled.Data.ToList();

        if (attemptIds.Count < batchSize)
        {
            var overdue = await _mediator.Send(
                new GetOverdueInProgressAttemptIdsQuery(request.UtcNow, batchSize), cancellationToken);

            if (!overdue.Success)
            {
                return RequestResponse<IReadOnlyList<Guid>>.Fail([.. overdue.Errors]);
            }

            var known = attemptIds.ToHashSet();
            attemptIds.AddRange(overdue.Data.Where(attemptId => !known.Contains(attemptId)));
        }

        var exhausted = await _mediator.Send(
            new GetExhaustedFinalizationAttemptIdsQuery(request.MaxFailures), cancellationToken);

        if (!exhausted.Success)
        {
            return RequestResponse<IReadOnlyList<Guid>>.Fail([.. exhausted.Errors]);
        }

        var exhaustedIds = exhausted.Data.ToHashSet();

        var due = attemptIds
            .Where(attemptId => !exhaustedIds.Contains(attemptId))
            .Take(batchSize)
            .ToList();

        return RequestResponse<IReadOnlyList<Guid>>.OK(due);
    }
}