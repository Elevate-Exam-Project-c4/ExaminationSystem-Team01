using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ClearLockout.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ClearLockout.Handlers
{
    public  class ClearLockoutCommandHandler : IRequestHandler<ClearLockoutCommand, RequestResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ClearLockoutCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse> Handle(ClearLockoutCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse.Fail(Error.NotFound("User.NotFound", "User not found."));

            var unlocked = await _userManager.SetLockoutEndDateAsync(user, null);

            if (!unlocked.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("User.LockoutNotCleared", "Could not clear the account lockout."));

            var cleared = await _userManager.ResetAccessFailedCountAsync(user);

            if (!cleared.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("User.FailedLoginsNotReset", "Could not reset the failed login counter."));

            return RequestResponse.OK();
        }
    }
}
