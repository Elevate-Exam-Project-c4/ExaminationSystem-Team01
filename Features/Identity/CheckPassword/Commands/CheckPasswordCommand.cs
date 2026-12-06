using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.CheckPassword.Commands
{
    public  record CheckPasswordCommand(Guid UserId, string Password) : IRequest<RequestResponse<bool>>;
}
