using System.Threading.Channels;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public sealed class DelayedAttemptFinalizerJob(
    IServiceScopeFactory scopeFactory, ILogger<DelayedAttemptFinalizerJob> logger) : BackgroundService
{
    private readonly Channel<(Guid AttemptId, DateTime Deadline)> _jobs =
        Channel.CreateUnbounded<(Guid, DateTime)>();

    public void Schedule(Guid attemptId, DateTime deadline) =>
        _jobs.Writer.TryWrite((attemptId, deadline));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var pending = new Dictionary<Guid, Task>();
        try
        {
            await foreach (var job in _jobs.Reader.ReadAllAsync(stoppingToken))
            {
                foreach (var id in pending.Where(x => x.Value.IsCompleted).Select(x => x.Key).ToArray())
                    pending.Remove(id);

                if (!pending.ContainsKey(job.AttemptId))
                    pending[job.AttemptId] = FinalizeAtDeadline(job.AttemptId, job.Deadline, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        finally
        {
            await Task.WhenAll(pending.Values);
        }
    }

    private async Task FinalizeAtDeadline(Guid attemptId, DateTime deadline, CancellationToken stoppingToken)
    {
        try
        {
            // SQL Server stores UTC deadlines without DateTimeKind.
            var delay = DateTime.SpecifyKind(deadline, DateTimeKind.Utc) - DateTime.UtcNow;
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, stoppingToken);

            using var scope = scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            await mediator.Send(new FinalizeAttemptsCommand(attemptId), stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        catch (Exception ex)
        {
            logger.LogError(ex, "Delayed finalization failed for {AttemptId}; recurring recovery will retry.", attemptId);
        }
    }
}
