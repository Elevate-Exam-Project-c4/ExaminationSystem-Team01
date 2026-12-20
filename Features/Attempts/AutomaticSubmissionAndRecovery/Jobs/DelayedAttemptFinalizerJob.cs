using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public class DelayedAttemptFinalizerJob
{
    private readonly IMediator _mediator;

    public DelayedAttemptFinalizerJob(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task FinalizeAsync(Guid attemptId)
    {
        await _mediator.Send(new FinalizeAttemptsCommand(attemptId));
    }
}