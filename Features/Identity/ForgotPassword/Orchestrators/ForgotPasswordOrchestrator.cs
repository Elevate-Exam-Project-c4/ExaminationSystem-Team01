using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.GetUserForLogin.Queries;
using exam_system.Features.Identity.InvalidateOtp.Commands;
using exam_system.Features.Identity.InvalidatePasswordResetToken.Commands;
using exam_system.Features.Identity.IssueOtp.Commands;
using exam_system.Features.Identity.SendPasswordResetEmail.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public  class ForgotPasswordOrchestrator : IRequestHandler<ForgotPasswordCommand, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly IValidator<ForgotPasswordCommand> _validator;

        public ForgotPasswordOrchestrator(IMediator mediator, IValidator<ForgotPasswordCommand> validator)
        {
            _mediator = mediator;
            _validator = validator;
        }

        public async Task<RequestResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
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

            var user = await _mediator.Send(new GetUserForLoginQuery(email), cancellationToken);

            if (!user.Success || user.Data.Status != AccountStatus.Active || !user.Data.EmailConfirmed)
                return RequestResponse.OK();

            var issued = await _mediator.Send(
                new IssueOtpCommand(email, OtpPurpose.PasswordReset, PasswordResetPolicy.ResendCooldown),
                cancellationToken);

            if (!issued.Success || !issued.Data.Issued)
                return RequestResponse.OK();

            // A replacement code also kills any reset token that is still outstanding
            await _mediator.Send(new InvalidatePasswordResetTokenCommand(email), cancellationToken);

            try
            {
                await _mediator.Send(new SendPasswordResetEmailCommand(email, issued.Data.Code!), cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                await _mediator.Send(new InvalidateOtpCommand(email, OtpPurpose.PasswordReset), CancellationToken.None);
            }

            return RequestResponse.OK();
        }
    }
}