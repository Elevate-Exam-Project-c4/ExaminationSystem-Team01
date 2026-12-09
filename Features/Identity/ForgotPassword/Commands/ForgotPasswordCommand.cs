using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public  record ForgotPasswordCommand(string Email) : IRequest<RequestResponse>;

}
