using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RecordFailedLogin.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.RecordFailedLogin.Handlers
{
    public  class RecordFailedLoginCommandHandler : IRequestHandler<RecordFailedLoginCommand, RequestResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RecordFailedLoginCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse> Handle(RecordFailedLoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse.Fail(Error.NotFound("User.NotFound", "User not found."));

            var updated = await _userManager.AccessFailedAsync(user);

            if (!updated.Succeeded)
                return RequestResponse.Fail(Error.Unexpected("User.FailedLoginNotRecorded", "Could not record the failed login."));

            return RequestResponse.OK();
        }
    }
}
