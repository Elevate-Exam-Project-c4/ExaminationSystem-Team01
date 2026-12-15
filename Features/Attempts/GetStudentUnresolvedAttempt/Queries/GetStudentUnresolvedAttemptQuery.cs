using exam_system.Features.Attempts.GetStudentUnresolvedAttempt.DTO;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetStudentUnresolvedAttempt.Queries
{
    public record GetStudentUnresolvedAttemptQuery : IRequest<RequestResponse<UnresolvedAttemptDto?>>
    {
    }
}
