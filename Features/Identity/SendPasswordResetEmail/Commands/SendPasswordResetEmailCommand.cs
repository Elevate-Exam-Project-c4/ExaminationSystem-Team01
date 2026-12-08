using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.SendPasswordResetEmail.Commands
{
    public  record SendPasswordResetEmailCommand(string Email, string Code) : IRequest<RequestResponse>;
}