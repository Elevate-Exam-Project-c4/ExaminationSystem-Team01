using exam_system.Common.Interfaces;
using exam_system.Features.Identity.InvalidateOtp.Commands;
using exam_system.Features.Identity.SendVerificationEmail.Commands;
using MediatR;

namespace exam_system.Features.Identity.Shared
{
    internal static class VerificationEmailDelivery
    {
        public static async Task TrySendAsync(
            IMediator mediator,
            ILogger logger,
            Guid userId,
            string email,
            string fullName,
            string code,
            CancellationToken cancellationToken)
        {
            try
            {
                await mediator.Send(new SendVerificationEmailCommand(email, fullName, code), cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "The verification email could not be sent for user {UserId}.", userId);

                await DiscardUndeliveredCodeAsync(mediator, logger, email);
            }
        }

        // A code nobody received must not block "resend" until it expires.
        private static async Task DiscardUndeliveredCodeAsync(IMediator mediator, ILogger logger, string email)
        {
            try
            {
                // CancellationToken.None: the cleanup must still run if the request was just cancelled.
                await mediator.Send(
                    new InvalidateOtpCommand(email, OtpPurpose.EmailVerification), CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Could not discard the undelivered verification code.");
            }
        }
    }
}