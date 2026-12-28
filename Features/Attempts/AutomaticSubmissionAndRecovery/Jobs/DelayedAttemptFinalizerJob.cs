using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public class DelayedAttemptFinalizerJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<DelayedAttemptFinalizerJob> _logger;

    public DelayedAttemptFinalizerJob(IMediator mediator, ILogger<DelayedAttemptFinalizerJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task FinalizeAsync(Guid attemptId)
    {
        var result = await _mediator.Send(new FinalizeAttemptsCommand(attemptId));

        if (!result.Success)
        {
            _logger.LogError( "Finalizing attempt {AttemptId} failed: {Errors}", attemptId, string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}")));
        }
    }
}
