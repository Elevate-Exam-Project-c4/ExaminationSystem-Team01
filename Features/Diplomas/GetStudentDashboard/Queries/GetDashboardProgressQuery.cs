using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Queries
{
    public record GetDashboardProgressQuery : IRequest<RequestResponse<IReadOnlyList<EnrolledDiplomaProgressDto>>>
    {
    }
}
