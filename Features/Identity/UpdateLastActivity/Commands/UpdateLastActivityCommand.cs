using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.UpdateLastActivity.Commands
{
    public  record UpdateLastActivityCommand(Guid UserId) : IRequest<RequestResponse>;
}
