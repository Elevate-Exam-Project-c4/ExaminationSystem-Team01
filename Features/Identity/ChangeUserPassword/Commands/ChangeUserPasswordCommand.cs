using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ChangeUserPassword.Commands
{
    public record ChangeUserPasswordCommand(Guid UserId, string NewPassword) : IRequest<RequestResponse>;
}