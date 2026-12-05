using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.IssueTokens.Commands
{
    public  record IssueTokensCommand(Guid UserId) : IRequest<RequestResponse<IssuedTokensDto>>;
}
