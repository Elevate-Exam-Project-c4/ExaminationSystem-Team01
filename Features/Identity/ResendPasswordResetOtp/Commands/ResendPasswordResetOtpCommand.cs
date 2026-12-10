using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ResendPasswordResetOtp.Commands
{
    public record ResendPasswordResetOtpCommand(string Email) : IRequest<RequestResponse>;
}
