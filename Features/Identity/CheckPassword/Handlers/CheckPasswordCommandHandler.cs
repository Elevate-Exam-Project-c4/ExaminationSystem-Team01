using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.CheckPassword.Commands;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.CheckPassword.Handlers
{
    public  class CheckPasswordCommandHandler : IRequestHandler<CheckPasswordCommand, RequestResponse<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckPasswordCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse<bool>> Handle(CheckPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse<bool>.Fail(Error.NotFound("User.NotFound", "User not found."));

            var matches = await _userManager.CheckPasswordAsync(user, request.Password);

            return RequestResponse<bool>.OK(matches);
        }
    }
}
