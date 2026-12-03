using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.ActivateUser.Commands;
using exam_system.Features.Identity.GetPendingUser.Queries;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Identity.VerifyOtp.Commands;
using exam_system.Features.Shared.Results;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Identity.VerifyEmailOtp.Orchestrators
{
    public sealed class VerifyEmailOtpOrchestrator : IRequestHandler<VerifyEmailOtpCommand, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly IValidator<VerifyEmailOtpCommand> _validator;

        public VerifyEmailOtpOrchestrator(IMediator mediator, IValidator<VerifyEmailOtpCommand> validator)
        {
            _mediator = mediator;
            _validator = validator;
        }
        private static RequestResponse InvalidCode() => RequestResponse.Fail( Error.Validation("Otp.Invalid", "The verification code is invalid or has expired.", "code"));

        public async Task<RequestResponse> Handle(VerifyEmailOtpCommand request, CancellationToken cancellationToken)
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

            var email = EmailNormalization.Clean(request.Email);
            var code = request.Code.Trim();

            var pending = await _mediator.Send(new GetPendingUserQuery(email), cancellationToken);

            if (!pending.Success || pending.Data.Status != AccountStatus.Pending)
                return InvalidCode();

            var verified = await _mediator.Send(new VerifyOtpCommand(email, OtpPurpose.EmailVerification, code), cancellationToken);

            if (!verified.Success)
                return RequestResponse.Fail(verified.Errors.ToArray());

            switch (verified.Data)
            {
                case OtpVerificationResult.Valid:
                    break;

                case OtpVerificationResult.TooManyAttempts:
                    return RequestResponse.Fail(Error.TooManyRequests("Otp.TooManyAttempts", "Too many wrong attempts. Please try again later."));

                default:
                    return InvalidCode();
            }

            var activated = await _mediator.Send(new ActivateUserCommand(pending.Data.Id), cancellationToken);

            if (!activated.Success)
                return RequestResponse.Fail(activated.Errors.ToArray());

            return RequestResponse.OK();
        }
    }
}