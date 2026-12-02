using exam_system.Common.Interfaces;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.InvalidateOtp.Commands
{
    public sealed record InvalidateOtpCommand(string Email, OtpPurpose Purpose): IRequest<RequestResponse>;
}