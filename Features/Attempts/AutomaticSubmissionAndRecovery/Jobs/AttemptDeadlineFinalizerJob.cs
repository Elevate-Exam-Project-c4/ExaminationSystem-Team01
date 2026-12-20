using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public class AttemptDeadlineFinalizerJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<AttemptDeadlineFinalizerJob> _logger;

    public AttemptDeadlineFinalizerJob(IMediator mediator, ILogger<AttemptDeadlineFinalizerJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task FinalizeAsync()
    {
        var result = await _mediator.Send(new FinalizeAttemptsCommand());

        if (!result.Success)
        {
            _logger.LogError("Deadline finalization failed: {Errors}", string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}")));
            return;
        }

        if (result.Data > 0)
            _logger.LogInformation("Finalized {Count} overdue attempts.", result.Data);
    }
}