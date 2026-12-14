using exam_system.Features.Attempts.GetDashboardAttemptStats.Queries;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators
{
    public record GetStudentDashboardOrchestrator : IRequest<RequestResponse<DashboardDto>>;
    public class GetStudentDashboardOrchestratorHandler : IRequestHandler<GetStudentDashboardOrchestrator, RequestResponse<DashboardDto>>
    {
        private readonly IMediator _mediator;

        public GetStudentDashboardOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<DashboardDto>> Handle(GetStudentDashboardOrchestrator request, CancellationToken cancellationToken)
        {
            var progress = await _mediator.Send(new GetDashboardProgressQuery(), cancellationToken);
            if (!progress.Success)
                return RequestResponse<DashboardDto>.Fail([.. progress.Errors]);

            var stats = await _mediator.Send(new GetDashboardAttemptStatsQuery(), cancellationToken);
            if (!stats.Success)
                return RequestResponse<DashboardDto>.Fail([.. stats.Errors]);

            return RequestResponse<DashboardDto>.OK(new DashboardDto
            {
                FinalizedAttemptsCount = stats.Data.FinalizedAttemptsCount,
                AverageScore = stats.Data.AverageScore,
                PassRate = stats.Data.PassRate,
                TimeSpentSeconds = stats.Data.TimeSpentSeconds,
                EnrolledDiplomas = progress.Data,
                RecentAttempts = stats.Data.RecentAttempts
            });
        }
    }
}
