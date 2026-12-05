using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ResetFailedLogins.Commands
{
    public sealed record ResetFailedLoginsCommand(Guid UserId) : IRequest<RequestResponse>;
}
