using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Orchestrators
{

    public record SubmitAttemptOrchestrator(Guid AttemptId) : IRequest<RequestResponse<AttemptSubmissionSummaryDto>>;

    public  class SubmitAttemptOrchestratorHandler : IRequestHandler<SubmitAttemptOrchestrator, RequestResponse<AttemptSubmissionSummaryDto>>
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;

        public SubmitAttemptOrchestratorHandler(IMediator mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<AttemptSubmissionSummaryDto>> Handle( SubmitAttemptOrchestrator request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
            {
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(
                    Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));
            }

           
            var finalization = await _mediator.Send( new FinalizeAttemptsCommand(request.AttemptId, studentId), cancellationToken);

            if (!finalization.Success)
            {
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail([.. finalization.Errors]);
            }

           
            return await _mediator.Send( new GetAttemptSubmissionSummaryQuery(request.AttemptId), cancellationToken);
        }
    }
}
