using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ChangeUserPassword.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ChangeUserPassword.Handlers
{
    public class ChangeUserPasswordCommandHandler : IRequestHandler<ChangeUserPasswordCommand, RequestResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ChangeUserPasswordCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse> Handle(ChangeUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse.Fail(Error.NotFound("User.NotFound", "User not found."));

            var removed = await _userManager.RemovePasswordAsync(user);

            if (!removed.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("Reset.PasswordNotChanged", "Could not change the password."));

            var added = await _userManager.AddPasswordAsync(user, request.NewPassword);

            if (!added.Succeeded)
            {
                if (added.Errors.All(e => e.Code.StartsWith("Password", StringComparison.Ordinal)))
                    return RequestResponse.Fail(
                        Error.Validation(
                            "Reset.PasswordRejected",
                            added.Errors.First().Description,
                            "newPassword"));

                return RequestResponse.Fail(
                    Error.Unexpected("Reset.PasswordNotChanged", "Could not change the password."));
            }

            return RequestResponse.OK();
        }
    }
}