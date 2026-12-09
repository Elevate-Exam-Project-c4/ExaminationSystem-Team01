using exam_system.Domain.Enums;
using exam_system.Features.Identity.GetUserForLogin.Queries;
using exam_system.Features.Identity.ResendPasswordResetOtp.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ResendPasswordResetOtp.Orchestrators
{
    public  class ResendPasswordResetOtpOrchestrator : IRequestHandler<ResendPasswordResetOtpCommand, RequestResponse>
    {
        private readonly IMediator _mediator;

        public ResendPasswordResetOtpOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(
            ResendPasswordResetOtpCommand request, CancellationToken cancellationToken)
        {
            var email = EmailNormalization.Clean(request.Email);

            var found = await _mediator.Send(new GetUserForLoginQuery(email), cancellationToken);

         if (!found.Success || found.Data.Status != AccountStatus.Active || !found.Data.EmailConfirmed)
                return RequestResponse.OK();

            await PasswordResetCodeIssuance.TryIssueAndSendAsync(_mediator, email, cancellationToken);

            return RequestResponse.OK();
        }
    }
}