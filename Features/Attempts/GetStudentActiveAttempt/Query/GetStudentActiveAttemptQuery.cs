using exam_system.Features.Attempts.GetStudentActiveAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetStudentActiveAttempt.Query
{
    public record GetStudentActiveAttemptQuery : IRequest<RequestResponse<ActiveAttemptDto?>>
    {
    }
}
