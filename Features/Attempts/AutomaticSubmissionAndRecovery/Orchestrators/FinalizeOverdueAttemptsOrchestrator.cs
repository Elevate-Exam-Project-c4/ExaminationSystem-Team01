using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.Extensions.Options;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.SubmitAttempt.Commands;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;

public record FinalizeOverdueAttemptsOrchestrator : IRequest<RequestResponse<FinalizeOverdueAttemptsResultDto>>;

public class FinalizeOverdueAttemptsOrchestratorHandler : IRequestHandler<FinalizeOverdueAttemptsOrchestrator, RequestResponse<FinalizeOverdueAttemptsResultDto>>
{
    private readonly IMediator _mediator;
    private readonly AttemptFinalizerSettings _settings;
    private readonly ILogger<FinalizeOverdueAttemptsOrchestratorHandler> _logger;

    public FinalizeOverdueAttemptsOrchestratorHandler(IMediator mediator, IOptions<AttemptFinalizerSettings> settings, ILogger<FinalizeOverdueAttemptsOrchestratorHandler> logger)
    {
        _mediator = mediator;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<RequestResponse<FinalizeOverdueAttemptsResultDto>> Handle(
        FinalizeOverdueAttemptsOrchestrator request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var due = await _mediator.Send(
            new GetDueAttemptIdsOrchestrator(utcNow, _settings.BatchSize),
            cancellationToken);

        if (!due.Success)
        {
            return RequestResponse<FinalizeOverdueAttemptsResultDto>.Fail([.. due.Errors]);
        }

        var dueAttemptIds = due.Data;

        var finalized = 0;
        var alreadyFinalized = 0;
        var failed = 0;

        foreach (var attemptId in dueAttemptIds)
        {
            try
            {
                var result = await _mediator.Send(
                    new SubmitAttemptCommand(attemptId, null), cancellationToken);

                if (!result.Success)
                {
                    failed++;
                    await ReportFailureAsync(
                        attemptId,
                        string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}")),
                        cancellationToken);
                    continue;
                }

                if (result.Data.Outcome == AttemptSubmissionOutcome.AlreadyFinalized)
                {
                    alreadyFinalized++;
                }
                else
                {
                    finalized++;
                }

                await DropScheduleAsync(attemptId, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                failed++;
                await ReportFailureAsync(attemptId, ex.Message, cancellationToken);
            }
        }

        return RequestResponse<FinalizeOverdueAttemptsResultDto>.OK(
            new FinalizeOverdueAttemptsResultDto(
                ExaminedAttempts: dueAttemptIds.Count,
                FinalizedAttempts: finalized,
                AlreadyFinalizedAttempts: alreadyFinalized,
                FailedAttempts: failed));
    }

    private async Task ReportFailureAsync(Guid attemptId, string reason, CancellationToken cancellationToken)
    {
        var failures = 0;

        try
        {
            var recorded = await _mediator.Send(
                new RecordFinalizationFailureOrchestrator(attemptId, _settings.MaxRetryBackoffMinutes), cancellationToken);

            if (recorded.Success)
            {
                failures = recorded.Data;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not record a finalization failure for attempt {AttemptId}.", attemptId);
        }

        if (failures >= _settings.WarnAfterFailures)
        {
            _logger.LogWarning("Attempt {AttemptId} has failed finalization {Failures} times (warning starts at {Threshold}). It stays InProgress and is retried once its backoff passes. Last error: {Reason}",
                attemptId,
                failures,
                _settings.WarnAfterFailures,
                reason);
            return;
        }

        _logger.LogError("Deadline sweep could not finalize attempt {AttemptId} (failure {Failures}): {Reason}", attemptId,failures, reason);
    }

    private async Task DropScheduleAsync(Guid attemptId, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new DeleteAttemptFinalizationScheduleCommand(attemptId), cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not drop the finalization schedule of attempt {AttemptId}.", attemptId);
        }
    }
}