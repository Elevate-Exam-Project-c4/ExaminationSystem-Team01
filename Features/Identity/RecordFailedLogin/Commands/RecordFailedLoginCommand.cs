using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.RecordFailedLogin.Commands
{
    public  record RecordFailedLoginCommand(Guid UserId) : IRequest<RequestResponse>;
}
