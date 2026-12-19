using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptHistory.Orchestrators
{
    public record GetAttemptHistoryOrchestrator(PaginationRequest Pagination) : IRequest<RequestResponse<PaginatedResult<AttemptHistoryItemDto>>>
    {
    }

    public class GetAttemptHistoryOrchestratorHandler : IRequestHandler<GetAttemptHistoryOrchestrator, RequestResponse<PaginatedResult<AttemptHistoryItemDto>>>
    {
        private readonly IMediator _mediator;

        public GetAttemptHistoryOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<PaginatedResult<AttemptHistoryItemDto>>> Handle(GetAttemptHistoryOrchestrator request, CancellationToken cancellationToken)
        {
            // (TO-DO) Step 1: finalize overdue attempts so a past deadline shows up as TimedOut with its score.
            // Shared finalizer (EXAM-135). Best effort on purpose: a history page must not fail just because the sweep
            // failed. It finalizes one batch and records its own failures, so some attempts can stay InProgress;
            // CanResume already requires a future Deadline, so such a row is never offered for resume.
            // var finalized = await _mediator.Send(new FinalizeOverdueAttemptsCommand(), cancellationToken);
            // if (!finalized.Success)
            //     return RequestResponse<AttemptResultDto>.Fail([.. finalized.Errors]);

            // Step 2: read the page.
            return await _mediator.Send(new GetAttemptHistoryQuery(request.Pagination), cancellationToken);

        }
    }
}
