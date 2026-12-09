using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands
{
    public record RefreshTokenCommand(string RawRefreshToken) : IRequest<RequestResponse<IssuedTokensDto>>;
}
