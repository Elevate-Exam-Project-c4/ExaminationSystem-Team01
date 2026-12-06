using exam_system.Features.Identity.GetUserForLogin.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.GetUserForLogin.Queries
{
    public  record GetUserForLoginQuery(string Email) : IRequest<RequestResponse<LoginUserDto>>;
}
