using System.Collections.Concurrent;
using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;

public sealed class AttemptAutoSubmissionScheduler : BackgroundService, IAttemptAutoSubmissionScheduler
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AttemptAutoSubmissionScheduler> _logger;
    private readonly ConcurrentDictionary<Guid, CancellationTokenSource> _scheduled = new();
    private CancellationToken _stoppingToken = CancellationToken.None;

    public AttemptAutoSubmissionScheduler(
        IServiceScopeFactory scopeFactory,
        ILogger<AttemptAutoSubmissionScheduler> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public void ScheduleAutoSubmission(Guid attemptId, DateTime deadlineUtc)
    {
        if (_stoppingToken.IsCancellationRequested)
            return;

        var utcDeadline = DateTime.SpecifyKind(deadlineUtc, DateTimeKind.Utc);
        var cts = CancellationTokenSource.CreateLinkedTokenSource(_stoppingToken);

        // Ensure automatic submission is arranged at most once per attempt.
        if (!_scheduled.TryAdd(attemptId, cts))
        {
            cts.Dispose();
            return;
        }

        _ = Task.Run(() => ExecuteScheduledSubmissionAsync(attemptId, utcDeadline, cts), cts.Token);
    }

    public void CancelScheduledAutoSubmission(Guid attemptId)
    {
        if (_scheduled.TryRemove(attemptId, out var cts))
        {
            try
            {
                cts.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }
            finally
            {
                cts.Dispose();
            }
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _stoppingToken = stoppingToken;

        // Recover any in-progress attempts after host startup.
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var attemptRepository = scope.ServiceProvider.GetRequiredService<IGenericRepository<QuizAttempt>>();
            var finalizationService = scope.ServiceProvider.GetRequiredService<IAttemptFinalizationService>();

            var inProgress = await attemptRepository.GetAllAsNoTracking()
                .Where(a => a.Status == AttemptStatus.InProgress)
                .Select(a => new { a.Id, a.Deadline })
                .ToListAsync(stoppingToken);

            var utcNow = DateTime.UtcNow;
            foreach (var item in inProgress)
            {
                var deadlineUtc = DateTime.SpecifyKind(item.Deadline, DateTimeKind.Utc);
                if (deadlineUtc <= utcNow)
                {
                    await finalizationService.FinalizeExpiredAttemptAsync(item.Id, stoppingToken);
                }
                else
                {
                    ScheduleAutoSubmission(item.Id, deadlineUtc);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to recover in-progress quiz attempts during startup.");
        }

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            foreach (var key in _scheduled.Keys.ToArray())
                CancelScheduledAutoSubmission(key);
        }
    }

    private async Task ExecuteScheduledSubmissionAsync(Guid attemptId, DateTime utcDeadline, CancellationTokenSource cts)
    {
        try
        {
            var delay = utcDeadline - DateTime.UtcNow;
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, cts.Token);

            if (cts.Token.IsCancellationRequested)
                return;

            using var scope = _scopeFactory.CreateScope();
            var finalizationService = scope.ServiceProvider.GetRequiredService<IAttemptFinalizationService>();
            await finalizationService.FinalizeExpiredAttemptAsync(attemptId, _stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during scheduled auto-submission for attempt {AttemptId}", attemptId);
        }
        finally
        {
            if (_scheduled.TryRemove(attemptId, out var removed))
                removed.Dispose();
            else
                cts.Dispose();
        }
    }
}
