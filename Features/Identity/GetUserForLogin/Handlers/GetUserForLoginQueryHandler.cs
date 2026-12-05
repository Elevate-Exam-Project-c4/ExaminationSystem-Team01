using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.GetUserForLogin.DTOs;
using exam_system.Features.Identity.GetUserForLogin.Queries;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.GetUserForLogin.Handlers
{
    public  class GetUserForLoginQueryHandler : IRequestHandler<GetUserForLoginQuery, RequestResponse<LoginUserDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetUserForLoginQueryHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse<LoginUserDto>> Handle(GetUserForLoginQuery request, CancellationToken cancellationToken)
        {
            var normalizedEmail = EmailNormalization.Normalized(request.Email);

            var user = await _userManager.Users
                .AsNoTracking()
                .Where(u => u.NormalizedEmail == normalizedEmail)
                .Select(u => new LoginUserDto(u.Id, u.Email!, u.Status, u.EmailConfirmed, u.LockoutEnabled, u.LockoutEnd, u.AccessFailedCount))
                .FirstOrDefaultAsync(cancellationToken);

            return user is null? RequestResponse<LoginUserDto>.Fail(Error.NotFound("User.NotFound", "User not found.")): RequestResponse<LoginUserDto>.OK(user);
        }
    }
}
