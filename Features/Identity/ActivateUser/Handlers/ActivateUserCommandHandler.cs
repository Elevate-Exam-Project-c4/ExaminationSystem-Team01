using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.ActivateUser.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ActivateUser.Handlers
{
    public  class ActivateUserCommandHandler : IRequestHandler<ActivateUserCommand, RequestResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ActivateUserCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse.Fail(Error.NotFound("User.NotFound", "User not found."));

            if (user.Status != AccountStatus.Pending)
                return RequestResponse.Fail(Error.Conflict("User.NotPending", "Account is not waiting for verification."));

            user.EmailConfirmed = true;
            user.Status = AccountStatus.Active;

            var updated = await _userManager.UpdateAsync(user);

            if (!updated.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("User.ActivationFailed", "Could not activate the account."));

            return RequestResponse.OK();
        }
    }
}