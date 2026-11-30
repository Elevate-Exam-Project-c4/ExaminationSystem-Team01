using exam_system.Features.Identity.GetPendingUser.DTOs;
using exam_system.Features.Identity.GetPendingUser.Queries;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.GetPendingUser.Handlers
{
    public sealed class GetPendingUserQueryHandler : IRequestHandler<GetPendingUserQuery, RequestResponse<PendingUserDto>>
    {
        private readonly AppDbContext _context;

        public GetPendingUserQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RequestResponse<PendingUserDto>> Handle(
            GetPendingUserQuery request, CancellationToken cancellationToken)
        {
            var normalizedEmail = EmailNormalization.Normalized(request.Email);

            var user = await _context.Users
                .AsNoTracking()
                .Where(u => u.NormalizedEmail == normalizedEmail)
                .Select(u => new PendingUserDto(u.Id, u.FullName, u.Status))
                .FirstOrDefaultAsync(cancellationToken);

            return user is null ? RequestResponse<PendingUserDto>.Fail(Error.NotFound("User.NotFound", "User not found.")) : RequestResponse<PendingUserDto>.OK(user);
        }
    }
}