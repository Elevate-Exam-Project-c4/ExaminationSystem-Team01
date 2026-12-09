using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ResetPassword.Commands
{
    public record ResetPasswordCommand(string ResetToken, string NewPassword, string ConfirmPassword) : IRequest<RequestResponse>;
}
