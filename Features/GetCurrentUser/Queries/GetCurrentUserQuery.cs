using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.GetCurrentUser.Queries
{
    public record GetCurrentUserQuery : IRequest<RequestResponse<string>>
    {
    }
}
