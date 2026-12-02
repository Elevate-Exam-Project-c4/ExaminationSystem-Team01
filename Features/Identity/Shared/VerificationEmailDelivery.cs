using exam_system.Common.Interfaces;
using exam_system.Features.Identity.InvalidateOtp.Commands;
using exam_system.Features.Identity.SendVerificationEmail.Commands;
using MediatR;

namespace exam_system.Features.Identity.Shared
{
    internal static class VerificationEmailDelivery
    {
        public static async Task TrySendAsync( IMediator mediator, Guid userId,string email,string fullName, string code, CancellationToken cancellationToken)
        {
            try
            {
                await mediator.Send(new SendVerificationEmailCommand(email, fullName, code), cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {

                await mediator.Send(new InvalidateOtpCommand(email, OtpPurpose.EmailVerification), CancellationToken.None);
            }
        }
    }
}