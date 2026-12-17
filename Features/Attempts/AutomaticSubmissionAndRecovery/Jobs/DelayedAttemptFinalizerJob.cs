using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public sealed class DelayedAttemptFinalizerJob(IMediator mediator)
{
    public async Task FinalizeAsync(Guid attemptId)
    {
        await mediator.Send(new FinalizeAttemptsCommand(attemptId));
    }
}
