using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.Register.Commands
{
    public sealed record RegisterCommand(string FullName, string Email, string Password) : IRequest<RequestResponse<RegisterResponseDto>>;

}