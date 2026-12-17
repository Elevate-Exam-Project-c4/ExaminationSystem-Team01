using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

// Independent recurring recovery, registered once by the application host.
public sealed class AttemptDeadlineFinalizerJob(
    IServiceScopeFactory scopeFactory,
    IOptions<AttemptFinalizerSettings> settings,
    ILogger<AttemptDeadlineFinalizerJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.Value.SweepIntervalSeconds));
        try
        {
            do
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    var result = await mediator.Send(new FinalizeAttemptsCommand(), stoppingToken);
                    if (!result.Success)
                        logger.LogError("Deadline sweep failed: {Errors}", string.Join("; ", result.Errors.Select(e => e.Code)));
                    else if (result.Data > 0)
                        logger.LogInformation("Deadline sweep finalized {Count} attempts.", result.Data);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Deadline sweep failed; the next sweep will retry.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown.
        }
    }
}
