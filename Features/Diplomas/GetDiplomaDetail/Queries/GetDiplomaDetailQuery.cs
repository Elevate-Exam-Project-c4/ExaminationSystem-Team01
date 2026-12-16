using exam_system.Features.Attempts.GetStudentActiveAttempt.DTOs;
using exam_system.Features.Attempts.GetStudentUnresolvedAttempt.DTO;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries
{
    public record GetDiplomaDetailQuery(Guid DiplomaId, UnresolvedAttemptDto? ActiveAttempt): IRequest<RequestResponse<DiplomaDetailDto>>
    {
    }
}
