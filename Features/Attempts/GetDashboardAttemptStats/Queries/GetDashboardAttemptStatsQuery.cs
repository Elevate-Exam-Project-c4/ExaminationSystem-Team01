using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetDashboardAttemptStats.Queries
{
    public record GetDashboardAttemptStatsQuery : IRequest<RequestResponse<AttemptStatsDto>>
    {
    }
}
