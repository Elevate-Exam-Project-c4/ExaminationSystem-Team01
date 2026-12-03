using exam_system.Common.Interfaces;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.VerifyOtp.Commands
{
    public record VerifyOtpCommand(string Email, OtpPurpose Purpose, string Code) : IRequest<RequestResponse<OtpVerificationResult>>;
}