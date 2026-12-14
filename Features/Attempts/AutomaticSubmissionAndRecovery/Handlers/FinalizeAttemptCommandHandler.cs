using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;


public  class FinalizeAttemptCommandHandler: IRequestHandler<FinalizeAttemptCommand, RequestResponse<AttemptSubmissionOutcome>>
{
    private readonly IMediator _mediator;

    public FinalizeAttemptCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<AttemptSubmissionOutcome>> Handle(FinalizeAttemptCommand request, CancellationToken cancellationToken)
    {
       
        var result = await _mediator.Send(new SubmitAttemptCommand(request.AttemptId, null), cancellationToken);

        if (!result.Success)
        {
            return RequestResponse<AttemptSubmissionOutcome>.Fail([.. result.Errors]);
        }

        return RequestResponse<AttemptSubmissionOutcome>.OK(result.Data.Outcome);
    }
}