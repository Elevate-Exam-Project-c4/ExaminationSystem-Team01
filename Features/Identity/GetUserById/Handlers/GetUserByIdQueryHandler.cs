using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.GetUserById.DTOs;
using exam_system.Features.Identity.GetUserById.Queries;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.GetUserById.Handlers
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, RequestResponse<ResetPasswordUserDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetUserByIdQueryHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<RequestResponse<ResetPasswordUserDto>> Handle( GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users
                .AsNoTracking()
                .Where(u => u.Id == request.UserId)
                .Select(u => new ResetPasswordUserDto(u.Id, u.Status, u.EmailConfirmed))
                .FirstOrDefaultAsync(cancellationToken);

            return user is null? RequestResponse<ResetPasswordUserDto>.Fail(Error.NotFound("User.NotFound", "User not found.")) : RequestResponse<ResetPasswordUserDto>.OK(user);
        }
    }
}