using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using exam_system.Features.Identity.InvalidateOtp.Commands;
using exam_system.Features.Identity.InvalidatePasswordResetToken.Commands;
using exam_system.Features.Identity.IssueOtp.Commands;
using exam_system.Features.Identity.SendPasswordResetEmail.Commands;
using MediatR;

namespace exam_system.Features.Identity.Shared
{
    internal static class PasswordResetCodeIssuance
    {
        public static async Task<bool> TryIssueAndSendAsync(IMediator mediator, string email, CancellationToken cancellationToken)
        {
            var issued = await mediator.Send( new IssueOtpCommand(email, OtpPurpose.PasswordReset, PasswordResetPolicy.ResendCooldown), cancellationToken);

            if (!issued.Success || !issued.Data.Issued)
                return false;

            var invalidated = await mediator.Send(
                new InvalidatePasswordResetTokenCommand(email), cancellationToken);

            if (!invalidated.Success)
                return false;

            var delivered = false;

            try
            {
                var sent = await mediator.Send(
                    new SendPasswordResetEmailCommand(email, issued.Data.Code!), cancellationToken);

                delivered = sent.Success;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                delivered = false;
            }

            if (delivered)
                return true;

            await mediator.Send( new InvalidateOtpCommand(email, OtpPurpose.PasswordReset), CancellationToken.None);

            return false;
        }
    }
}