using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptResults.Orchestrators
{
    public record GetAttemptResultOrchestrator(Guid AttemptId) : IRequest<RequestResponse<GetAttemptResultDto>>
    {
    }

    public class GetAttemptResultOrchestratorHandler : IRequestHandler<GetAttemptResultOrchestrator, RequestResponse<GetAttemptResultDto>>
    {
        private readonly IMediator _mediator;

        public GetAttemptResultOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<GetAttemptResultDto>> Handle(GetAttemptResultOrchestrator request, CancellationToken cancellationToken)
        {
            if (request.AttemptId == Guid.Empty)
                return RequestResponse<GetAttemptResultDto>.Fail(
                    Error.Validation("Attempt.Invalid", "AttemptId is required.", "AttemptId"));

            // Step 1: the summary. This is where 404 (missing), 403 (not the owner) and 409 (not finalized) come from.
            var summary = await _mediator.Send(new GetAttemptResultSummaryQuery(request.AttemptId), cancellationToken);
            if (!summary.Success)
                return RequestResponse<GetAttemptResultDto>.Fail([.. summary.Errors]);

            var result = summary.Data;
            var now = DateTime.UtcNow;     // server time only; equality with the release time counts as released

            // Rule 1: before EndDate + DurationMinutes the review stays locked for EVERYONE, even if all attempts are done.
            if (now < result.ReviewReleaseAt)
            {
                result.ReviewLockReason = ReviewLockReason.BeforeReleaseTime;
                return RequestResponse<GetAttemptResultDto>.OK(result);
            }

            // Rule 2: at or after the release time, every attempt on the quiz must be finalized first.
            // Finalize the overdue ones, then count what is still pending.
            // TODO(EXAM-135): enable once the shared command exists, using its real name and signature.
            // var finalized = await _mediator.Send(new FinalizeOverdueAttemptsCommand(), cancellationToken);
            // if (!finalized.Success)
            //     return RequestResponse<AttemptResultDto>.Fail([.. finalized.Errors]);
            var pending = await _mediator.Send(new CountUnfinalizedAttemptsQuery(result.QuizId), cancellationToken);
            if (!pending.Success)
                return RequestResponse<GetAttemptResultDto>.Fail([.. pending.Errors]);

            // Still pending (or finalization not wired up yet): stay locked and return the summary only.
            if (pending.Data > 0)
            {
                result.ReviewLockReason = ReviewLockReason.AttemptsPendingFinalization;
                return RequestResponse<GetAttemptResultDto>.OK(result);
            }

            // Released: attach the per-question breakdown from the snapshot.
            var review = await _mediator.Send(new GetAttemptReviewQuery(request.AttemptId), cancellationToken);
            if (!review.Success)
                return RequestResponse<GetAttemptResultDto>.Fail([.. review.Errors]);

            result.IsReviewAvailable = true;
            result.Review = review.Data;

            return RequestResponse<GetAttemptResultDto>.OK(result);
        }
    }
}
