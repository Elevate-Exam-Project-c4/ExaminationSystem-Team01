using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.SendVerificationEmail.Commands
{
    public sealed record SendVerificationEmailCommand(string Email, string FullName, string Code) : IRequest<RequestResponse>;
}