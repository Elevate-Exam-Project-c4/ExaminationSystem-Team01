using exam_system.Features.Attempts.GetDashboardAttemptStats.Queries;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators
{
    public record GetStudentDashboardOrchestrator : IRequest<RequestResponse<DashboardDto>>
    {
    }

    public class GetStudentDashboardOrchestratorHandler : IRequestHandler<GetStudentDashboardOrchestrator, RequestResponse<DashboardDto>>
    {
        private readonly IMediator _mediator;

        public GetStudentDashboardOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<DashboardDto>> Handle(GetStudentDashboardOrchestrator request, CancellationToken cancellationToken)
        {
            // Step 1: finalize overdue attempts BEFORE reading anything, so scores, pass rate, time spent and
            // progress all come from final statuses. Shared command from EXAM-135 (same logic as the recovery job).
            // TODO(EXAM-135): enable once that command exists, using its real name and signature.
            // var finalized = await _mediator.Send(new FinalizeOverdueAttemptsCommand(), cancellationToken);
            // if (!finalized.Success)
            //     return RequestResponse<DashboardDto>.Fail([.. finalized.Errors]);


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
