using exam_system.Features.Identity.GetPendingUser.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.GetPendingUser.Queries
{
    public sealed record GetPendingUserQuery(string Email) : IRequest<RequestResponse<PendingUserDto>>;
}