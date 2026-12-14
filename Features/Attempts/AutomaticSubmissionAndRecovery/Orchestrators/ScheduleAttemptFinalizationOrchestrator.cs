using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;

public record ScheduleAttemptFinalizationOrchestrator(Guid AttemptId) : IRequest<RequestResponse<Guid>>;

public class ScheduleAttemptFinalizationOrchestratorHandler
    : IRequestHandler<ScheduleAttemptFinalizationOrchestrator, RequestResponse<Guid>>
{
    private readonly IMediator _mediator;

    public ScheduleAttemptFinalizationOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<Guid>> Handle(
        ScheduleAttemptFinalizationOrchestrator request, CancellationToken cancellationToken)
    {
        var attempt = await _mediator.Send(new GetAttemptStateQuery(request.AttemptId), cancellationToken);

        if (!attempt.Success)
        {
            return RequestResponse<Guid>.Fail([.. attempt.Errors]);
        }

        if (attempt.Data.Status != AttemptStatus.InProgress)
        {
            return RequestResponse<Guid>.Fail(
                Error.Conflict("Attempt.NotInProgress",
                    $"Attempt with id '{request.AttemptId}' is '{attempt.Data.Status}', so it cannot be scheduled for finalization."));
        }

        if (attempt.Data.Deadline == default)
        {
            return RequestResponse<Guid>.Fail(
                Error.Conflict("Attempt.NoDeadline",
                    $"Attempt with id '{request.AttemptId}' has no stored Deadline to schedule against."));
        }

        return await _mediator.Send(
            new CreateAttemptFinalizationScheduleCommand(attempt.Data.AttemptId, attempt.Data.Deadline),
            cancellationToken);
    }
}
