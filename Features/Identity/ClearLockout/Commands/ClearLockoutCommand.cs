using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ClearLockout.Commands
{
    public  record ClearLockoutCommand(Guid UserId) : IRequest<RequestResponse>;

}
