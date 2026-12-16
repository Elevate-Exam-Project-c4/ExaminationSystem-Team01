using exam_system.Features.Identity.RefreshToken.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Queries
{
    public record GetRefreshTokenForRotationQuery(string TokenHash) : IRequest<RequestResponse<RefreshTokenForRotationDto>>;
}