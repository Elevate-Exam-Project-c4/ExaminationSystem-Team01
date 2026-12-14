using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.Extensions.Options;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;

public  record FinalizeOverdueAttemptsOrchestrator: IRequest<RequestResponse<FinalizeOverdueAttemptsResultDto>>;

public sealed class FinalizeOverdueAttemptsOrchestratorHandler: IRequestHandler<FinalizeOverdueAttemptsOrchestrator, RequestResponse<FinalizeOverdueAttemptsResultDto>>
{
    private readonly IMediator _mediator;
    private readonly AttemptFinalizerSettings _settings;
    private readonly ILogger<FinalizeOverdueAttemptsOrchestratorHandler> _logger;

    public FinalizeOverdueAttemptsOrchestratorHandler( IMediator mediator,IOptions<AttemptFinalizerSettings> settings,ILogger<FinalizeOverdueAttemptsOrchestratorHandler> logger)
    {
        _mediator = mediator;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<RequestResponse<FinalizeOverdueAttemptsResultDto>> Handle(
        FinalizeOverdueAttemptsOrchestrator request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var dueAttemptIds = await _mediator.Send(
            new GetDueAttemptIdsQuery(utcNow, _settings.BatchSize), cancellationToken);

        var finalized = 0;
        var alreadyFinalized = 0;
        var failed = 0;

        foreach (var attemptId in dueAttemptIds)
        {
            try
            {
                var result = await _mediator.Send(new FinalizeAttemptCommand(attemptId), cancellationToken);

                if (!result.Success)
                {
                    failed++;
                    _logger.LogError(
                        "Deadline sweep could not finalize attempt {AttemptId}: {Errors}",
                        attemptId,
                        string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}")));
                    continue;
                }

                if (result.Data == AttemptSubmissionOutcome.AlreadyFinalized)
                {
                    alreadyFinalized++;
                }
                else
                {
                    finalized++;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                failed++;
                _logger.LogError(ex, "Deadline sweep threw while finalizing attempt {AttemptId}.", attemptId);
            }
        }

        return RequestResponse<FinalizeOverdueAttemptsResultDto>.OK(
            new FinalizeOverdueAttemptsResultDto(
                ExaminedAttempts: dueAttemptIds.Count,
                FinalizedAttempts: finalized,
                AlreadyFinalizedAttempts: alreadyFinalized,
                FailedAttempts: failed));
    }
}