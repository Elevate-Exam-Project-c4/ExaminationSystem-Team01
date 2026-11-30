using exam_system.Features.Identity.CreateUser.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.CreateUser.Commands
{
    public record CreateUserCommand(string FullName, string Email, string Password) : IRequest<RequestResponse<CreateUserResponseDto>>;
}