using exam_system.Domain.Enums;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.GetUserForLogin.Queries;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{

    public class ForgotPasswordOrchestrator : IRequestHandler<ForgotPasswordCommand, RequestResponse>
    {
        private readonly IMediator _mediator;

        public ForgotPasswordOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var email = EmailNormalization.Clean(request.Email);

            var user = await _mediator.Send(new GetUserForLoginQuery(email), cancellationToken);

            if (!user.Success || user.Data.Status != AccountStatus.Active || !user.Data.EmailConfirmed)
                return RequestResponse.OK();

            await PasswordResetCodeIssuance.TryIssueAndSendAsync(_mediator, email, cancellationToken);

            return RequestResponse.OK();
        }
    }
}