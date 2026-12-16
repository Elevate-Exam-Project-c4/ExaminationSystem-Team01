using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Shared
{
    public static class AnalyticsQueryExtensions
    {
        public static IQueryable<QuizAttempt> ApplyAnalyticsFilters(this IQueryable<QuizAttempt> query, AnalyticsFilterDto filter)
        {
            // When filtering by Diploma, include historical attempts
            // even if their Quiz has been soft-deleted.
            if (filter.DiplomaId.HasValue)
            {
                query = query.IgnoreQueryFilters();
            }

            // Explicitly exclude deleted attempts.
            query = query.Where(a => !a.IsDeleted);

            // Only finalized attempts.
            query = query.Where(a =>a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut);

            // Submitted attempts must have an effective submission time.
            query = query.Where(a => a.Status == AttemptStatus.TimedOut ||a.SubmittedAt.HasValue);

            // Diploma filter.
            if (filter.DiplomaId.HasValue)
            {
                var diplomaId = filter.DiplomaId.Value;

                query = query.Where(a => a.Quiz.DiplomaId == diplomaId);
            }

            // From date - inclusive.
            if (filter.From.HasValue)
            {
                var fromUtc = filter.From.Value.UtcDateTime;

                query = query.Where(a =>(a.Status == AttemptStatus.Submitted && a.SubmittedAt!.Value >= fromUtc) 
                                      ||(a.Status == AttemptStatus.TimedOut &&  a.Deadline >= fromUtc));
            }

            // To date - inclusive.
            if (filter.To.HasValue)
            {
                var toUtc = filter.To.Value.UtcDateTime;

                query = query.Where(a => (a.Status == AttemptStatus.Submitted && a.SubmittedAt!.Value <= toUtc) 
                                        ||(a.Status == AttemptStatus.TimedOut && a.Deadline <= toUtc));
            }

            return query;
        }
    }
}
