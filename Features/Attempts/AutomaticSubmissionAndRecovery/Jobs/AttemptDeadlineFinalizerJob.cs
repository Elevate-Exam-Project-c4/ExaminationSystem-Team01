using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using MediatR;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs
{
    public  class AttemptDeadlineFinalizerJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly AttemptFinalizerSettings _settings;
        private readonly ILogger<AttemptDeadlineFinalizerJob> _logger;

        public AttemptDeadlineFinalizerJob( IServiceScopeFactory scopeFactory, IOptions<AttemptFinalizerSettings> settings,ILogger<AttemptDeadlineFinalizerJob> logger)
        {
            _scopeFactory = scopeFactory;
            _settings = settings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_settings.SweepIntervalSeconds));

            do
            {
                await RunSweepAsync(stoppingToken);
            }
            while (await WaitForNextTickAsync(timer, stoppingToken));
        }

        private async Task RunSweepAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                var result = await mediator.Send(new FinalizeOverdueAttemptsCommand(), stoppingToken);

                if (!result.Success)
                {
                    _logger.LogError(
                        "Deadline sweep failed: {Errors}",
                        string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}")));
                    return;
                }

                if (result.Data.ExaminedAttempts > 0)
                {
                    _logger.LogInformation(
                        "Deadline sweep examined {Examined} overdue attempts: {Finalized} finalized, {Already} already finalized, {Failed} failed.",
                        result.Data.ExaminedAttempts,
                        result.Data.FinalizedAttempts,
                        result.Data.AlreadyFinalizedAttempts,
                        result.Data.FailedAttempts);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Deadline sweep threw an unexpected exception.");
            }
        }

        private static async Task<bool> WaitForNextTickAsync(PeriodicTimer timer, CancellationToken stoppingToken)
        {
            try
            {
                return await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return false;
            }
        }
    }
}
