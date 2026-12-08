using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.InvalidatePasswordResetToken.Commands
{
    public  record InvalidatePasswordResetTokenCommand(string Email) : IRequest<RequestResponse>;
}