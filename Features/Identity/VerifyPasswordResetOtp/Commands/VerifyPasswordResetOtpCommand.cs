using exam_system.Features.Identity.VerifyPasswordResetOtp.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.VerifyPasswordResetOtp.Commands
{
    public record VerifyPasswordResetOtpCommand(string Email, string Code) : IRequest<RequestResponse<PasswordResetTokenDto>>;
}
