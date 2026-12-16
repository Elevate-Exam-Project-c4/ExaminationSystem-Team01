using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.RevokeRefreshToken.Commands
{
    public record RevokeRefreshTokenCommand(  Guid TokenId, DateTime RevokedAt, string? ReplacedByTokenHash) : IRequest<RequestResponse>;
}
