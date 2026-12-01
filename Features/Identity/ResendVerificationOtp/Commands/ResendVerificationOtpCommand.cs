using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ResendVerificationOtp.Commands
{
    public  record ResendVerificationOtpCommand(string Email) : IRequest<RequestResponse>;

}
