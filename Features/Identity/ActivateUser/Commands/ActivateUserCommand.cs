using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ActivateUser.Commands
{
    public sealed record ActivateUserCommand(Guid UserId) : IRequest<RequestResponse>;
}