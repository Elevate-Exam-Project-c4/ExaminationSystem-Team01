using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Handlers
{
    public class GetDiplomaAverageScoresQueryHandler: IRequestHandler< GetDiplomaAverageScoresQuery,RequestResponse<List<DiplomaAverageScoreDto>>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public GetDiplomaAverageScoresQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<List<DiplomaAverageScoreDto>>> Handle(GetDiplomaAverageScoresQuery request, CancellationToken cancellationToken)
        {
            // 1. Get finalized attempts.
            // Ignore Quiz soft-delete filter to preserve historical attempts.
            var query = _attemptRepository.GetAllAsNoTracking() .IgnoreQueryFilters().Where(a => !a.IsDeleted)
                .Where(a =>
                    (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut) &&
                    (a.Status == AttemptStatus.TimedOut ||a.SubmittedAt.HasValue))
                // An attempt without a stored score cannot contribute
                // to the average.
                .Where(a => a.Score.HasValue);

            // 2. Diploma filter.
            if (request.Filter.DiplomaId.HasValue)
            {
                var diplomaId = request.Filter.DiplomaId.Value;

                query = query.Where(a => a.Quiz.DiplomaId == diplomaId);
            }

            // 3. From date - use effective submission time.
            if (request.Filter.From.HasValue)
            {
                var fromUtc = request.Filter.From.Value.UtcDateTime;

                query = query.Where(a =>(a.Status == AttemptStatus.Submitted && a.SubmittedAt!.Value >= fromUtc) 
                || (a.Status == AttemptStatus.TimedOut &&a.Deadline >= fromUtc));
            }

            // 4. To date - use effective submission time.
            if (request.Filter.To.HasValue)
            {
                var toUtc = request.Filter.To.Value.UtcDateTime;

                query = query.Where(a => (a.Status == AttemptStatus.Submitted && a.SubmittedAt!.Value <= toUtc) ||

                    (a.Status == AttemptStatus.TimedOut &&  a.Deadline <= toUtc));
            }

            // 5. Group attempts by Diploma and calculate average score.
            var rows = await query.GroupBy(a => new
                {
                    DiplomaId = a.Quiz.DiplomaId,
                    DiplomaTitle = a.Quiz.Diploma.Title
                }).Select(g => new
                {
                    g.Key.DiplomaId,
                    g.Key.DiplomaTitle,
                    AttemptCount = g.Count(),
                    AverageScore = g.Average(a => a.Score!.Value)
                }).OrderBy(x => x.DiplomaTitle).ToListAsync(cancellationToken);

            // 6. Map results.
            var result = rows.Select(x => new DiplomaAverageScoreDto(
                    x.DiplomaId,
                    x.DiplomaTitle,
                    x.AttemptCount,
                    Math.Round(x.AverageScore, 2))) .ToList();

            return RequestResponse<List<DiplomaAverageScoreDto>>.OK(result);
        }
    }
}
