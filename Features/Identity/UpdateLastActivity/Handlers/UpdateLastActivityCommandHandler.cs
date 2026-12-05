using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.UpdateLastActivity.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.UpdateLastActivity.Handlers
{
    public  class UpdateLastActivityCommandHandler : IRequestHandler<UpdateLastActivityCommand, RequestResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UpdateLastActivityCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse> Handle(UpdateLastActivityCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse.Fail(Error.NotFound("User.NotFound", "User not found."));

            user.LastActivityAt = DateTime.UtcNow;

            var updated = await _userManager.UpdateAsync(user);

            if (!updated.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("User.LastActivityNotUpdated", "Could not update the last activity time."));

            return RequestResponse.OK();
        }
    }
}
