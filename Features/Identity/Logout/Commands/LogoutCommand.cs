using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.Logout.Commands
{
    public  record LogoutCommand(string RawRefreshToken) : IRequest<RequestResponse>;

}
