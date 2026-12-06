using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ResetFailedLogins.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ResetFailedLogins.Handlers
{
    public  class ResetFailedLoginsCommandHandler : IRequestHandler<ResetFailedLoginsCommand, RequestResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ResetFailedLoginsCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse> Handle(ResetFailedLoginsCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse.Fail(Error.NotFound("User.NotFound", "User not found."));

            var reset = await _userManager.ResetAccessFailedCountAsync(user);

            if (!reset.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("User.FailedLoginsNotReset", "Could not reset the failed login counter."));

            return RequestResponse.OK();
        }
    }
}
