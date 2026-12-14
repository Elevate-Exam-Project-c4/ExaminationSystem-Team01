using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Handlers
{
    public class GetDailyAttemptCountsQueryHandler: IRequestHandler<GetDailyAttemptCountsQuery,RequestResponse<List<DailyAttemptCountDto>>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public GetDailyAttemptCountsQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<List<DailyAttemptCountDto>>> Handle(GetDailyAttemptCountsQuery request, CancellationToken cancellationToken)
        {
            var query = _attemptRepository.GetAllAsNoTracking();

            // Preserve attempts belonging to soft-deleted quizzes.
            if (request.Filter.DiplomaId.HasValue)
            {
                var diplomaId = request.Filter.DiplomaId.Value;

                query = query
                    .IgnoreQueryFilters()
                    .Where(a => !a.IsDeleted)
                    .Where(a => a.Quiz.DiplomaId == diplomaId);
            }

            if (request.Filter.From.HasValue)
            {
                var fromUtc = request.Filter.From.Value.UtcDateTime;

                query = query.Where(a => a.StartTime >= fromUtc);
            }

            if (request.Filter.To.HasValue)
            {
                var toUtc = request.Filter.To.Value.UtcDateTime;

                query = query.Where(a => a.StartTime <= toUtc);
            }

            // Group all statuses by UTC start date.
            var rows = await query
                .GroupBy(a => a.StartTime.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    AttemptCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync(cancellationToken);

           
            var result = rows
                .Select(x => new DailyAttemptCountDto(
                    DateTime.SpecifyKind(x.Date.Date, DateTimeKind.Utc),
                    x.AttemptCount)).ToList();

            return RequestResponse<List<DailyAttemptCountDto>>.OK(result);
        }
    }
}
