using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

// One hosted, deadline-ordered scheduler, rather than a polling scan or a request-scoped delay.
// A fresh DI scope is created only when a scheduled attempt is due. The recurring sweep
// recovers missed jobs after a restart or a transient failure.
public sealed class DelayedAttemptFinalizerJob(
    IServiceScopeFactory scopeFactory, ILogger<DelayedAttemptFinalizerJob> logger) : BackgroundService
{
    private readonly object _gate = new();
    private readonly PriorityQueue<Guid, DateTime> _pending = new();
    private readonly HashSet<Guid> _scheduled = [];
    private readonly SemaphoreSlim _changed = new(0, 1);

    public void Schedule(Guid attemptId, DateTime deadline)
    {
        if (attemptId == Guid.Empty || deadline == default)
            throw new ArgumentException("A valid attempt ID and deadline are required.");

        // SQL Server materializes DateTime without Kind; our stored deadlines are UTC.
        var dueAt = DateTime.SpecifyKind(deadline, DateTimeKind.Utc);
        lock (_gate)
        {
            if (!_scheduled.Add(attemptId))
                return; // Resume or simultaneous Start cannot queue a second delayed job.

            _pending.Enqueue(attemptId, dueAt);
            if (_changed.CurrentCount == 0)
                _changed.Release();
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                Guid? dueAttempt = null;
                TimeSpan? wait = null;

                lock (_gate)
                {
                    if (_pending.TryPeek(out var attemptId, out var deadline))
                    {
                        var remaining = deadline - DateTime.UtcNow;
                        if (remaining <= TimeSpan.Zero)
                            dueAttempt = _pending.Dequeue();
                        else
                            wait = remaining < TimeSpan.FromHours(1) ? remaining : TimeSpan.FromHours(1);
                    }
                }

                if (dueAttempt is Guid id)
                {
                    try
                    {
                        using var scope = scopeFactory.CreateScope();
                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                        var result = await mediator.Send(new FinalizeAttemptsCommand(id), stoppingToken);
                        if (!result.Success)
                            logger.LogWarning("Delayed finalization of {AttemptId} failed: {Errors}",
                                id, string.Join("; ", result.Errors.Select(e => e.Code)));
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Delayed finalization of {AttemptId} failed; the recurring job will retry.", id);
                    }
                    finally
                    {
                        lock (_gate)
                            _scheduled.Remove(id);
                    }

                    continue;
                }

                if (wait is TimeSpan delay)
                    await _changed.WaitAsync(delay, stoppingToken);
                else
                    await _changed.WaitAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The independent recurring sweep recovers any remaining overdue attempts.
        }
    }
}
