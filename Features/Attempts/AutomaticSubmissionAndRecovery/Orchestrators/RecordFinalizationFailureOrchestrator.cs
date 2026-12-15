using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;

public record RecordFinalizationFailureOrchestrator(Guid AttemptId, int MaxRetryBackoffMinutes): IRequest<RequestResponse<int>>;

public class RecordFinalizationFailureOrchestratorHandler : IRequestHandler<RecordFinalizationFailureOrchestrator, RequestResponse<int>>
{
    private readonly IMediator _mediator;

    public RecordFinalizationFailureOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<int>> Handle( RecordFinalizationFailureOrchestrator request, CancellationToken cancellationToken)
    {
        var attempt = await _mediator.Send(new GetAttemptStateQuery(request.AttemptId), cancellationToken);

        if (!attempt.Success)
        {
            return RequestResponse<int>.Fail([.. attempt.Errors]);
        }

        if (attempt.Data.Status != AttemptStatus.InProgress)
        {
            return RequestResponse<int>.OK(0);
        }

        return await _mediator.Send( new IncrementAttemptFinalizationFailureCommand( attempt.Data.AttemptId, attempt.Data.Deadline, request.MaxRetryBackoffMinutes), cancellationToken);
    }
}