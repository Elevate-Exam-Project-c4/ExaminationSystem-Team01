using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.GetPendingUser.Queries;
using exam_system.Features.Identity.IssueOtp.Commands;
using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Identity.ResendVerificationOtp.Orchestrators
{
    public  class ResendVerificationOtpOrchestrator : IRequestHandler<ResendVerificationOtpCommand, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly IValidator<ResendVerificationOtpCommand> _validator;

        public ResendVerificationOtpOrchestrator( IMediator mediator,IValidator<ResendVerificationOtpCommand> validator)
        {
            _mediator = mediator;
            _validator = validator;
        }

        public async Task<RequestResponse> Handle(ResendVerificationOtpCommand request, CancellationToken cancellationToken)
        {
            #region Validation [TODO : Pipeline Behavior ]
            var validation = await _validator.ValidateAsync(request, cancellationToken);
            var failure = validation.Errors.FirstOrDefault();

            if (failure is not null)
                return RequestResponse.Fail(
                    Error.Validation(
                        string.IsNullOrWhiteSpace(failure.ErrorCode) ? "Validation.Failed" : failure.ErrorCode,
                        failure.ErrorMessage,
                        char.ToLowerInvariant(failure.PropertyName[0]) + failure.PropertyName[1..]));
            #endregion

            var pending = await _mediator.Send(new GetPendingUserQuery(request.Email), cancellationToken);

            if (!pending.Success || pending.Data.Status != AccountStatus.Pending)
                return RequestResponse.OK();

            var user = pending.Data;
            var email = EmailNormalization.Clean(request.Email);

            var issued = await _mediator.Send(new IssueOtpCommand(email, OtpPurpose.EmailVerification), cancellationToken);

            if (!issued.Success)
            {
                return RequestResponse.Fail(issued.Errors.ToArray());
            }

            if (!issued.Data.Issued)
            {
                var seconds = (int)Math.Ceiling(issued.Data.RetryAfter.TotalSeconds);

                return RequestResponse.Fail( Error.TooManyRequests("Otp.ResendTooSoon", $"A verification code was already sent. Try again in {seconds} seconds."));
            }

            await VerificationEmailDelivery.TrySendAsync(_mediator, user.Id, email, user.FullName, issued.Data.Code!, cancellationToken);

            return RequestResponse.OK();
        }
    }

}
