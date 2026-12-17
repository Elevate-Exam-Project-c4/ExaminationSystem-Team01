using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

internal static class AttemptFinalizationUpdate
{
    // Grade and finalize in one SQL UPDATE. No materialized attempts or IDs.
    // Use integer arithmetic for hundredths of a percent to preserve Math.Round(decimal, 2)
    // midpoint-to-even behavior (SQL Server ROUND uses midpoint-away-from-zero).
    internal static Task<int> ExecuteAsync(
        IQueryable<QuizAttempt> candidates, DateTime utcNow, string auditActor,
        CancellationToken cancellationToken)
    {
        var graded = candidates
            .Where(a => a.AttemptQuestions.Any())
            .Select(a => new
            {
                Attempt = a,
                Total = a.AttemptQuestions.LongCount(),
                Scaled = 10000L * a.AttemptQuestions.LongCount(q =>
                    q.Answer != null && q.AttemptQuestionChoices.Any(c =>
                        c.IsCorrect && c.ChoiceId == q.Answer.SelectedChoiceId))
            })
            .Select(x => new
            {
                x.Attempt,
                x.Total,
                Whole = x.Scaled / x.Total,
                Remainder = x.Scaled % x.Total
            })
            .Select(x => new
            {
                x.Attempt,
                Score = (decimal)(x.Whole +
                    (2L * x.Remainder > x.Total ||
                     (2L * x.Remainder == x.Total && x.Whole % 2L != 0L) ? 1L : 0L)) / 100m
            });

        return graded.ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Attempt.Status, x => x.Attempt.Deadline <= utcNow
                ? AttemptStatus.TimedOut : AttemptStatus.Submitted)
            .SetProperty(x => x.Attempt.SubmittedAt, x => (DateTime?)(x.Attempt.Deadline <= utcNow
                ? x.Attempt.Deadline : utcNow))
            .SetProperty(x => x.Attempt.Score, x => (decimal?)x.Score)
            .SetProperty(x => x.Attempt.Passed, x => (bool?)(x.Score >= x.Attempt.PassScoreSnapshot))
            .SetProperty(x => x.Attempt.UpdatedAt, utcNow)
            .SetProperty(x => x.Attempt.UpdatedBy, auditActor),
            cancellationToken);
    }
}
