using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.Login.Commands
{
    public  record LoginCommand(string Email, string Password) : IRequest<RequestResponse<IssuedTokensDto>>;
}
