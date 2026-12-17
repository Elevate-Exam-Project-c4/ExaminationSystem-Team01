using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public sealed class AttemptDeadlineFinalizerJob(IMediator mediator)
{
    public async Task FinalizeAsync()
    {
        await mediator.Send(new FinalizeAttemptsCommand());
    }
}
