using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.RevokeAllRefreshSessions.Commands
{
    public record RevokeAllRefreshSessionsCommand(Guid UserId) : IRequest<RequestResponse>;
}