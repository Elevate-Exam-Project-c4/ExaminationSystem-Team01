using exam_system.Features.Identity.GetUserById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.GetUserById.Queries
{
    public record GetUserByIdQuery(Guid UserId) : IRequest<RequestResponse<ResetPasswordUserDto>>;
}