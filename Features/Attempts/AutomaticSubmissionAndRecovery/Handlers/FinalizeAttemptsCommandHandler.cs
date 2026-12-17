using exam_system.Common.Audit;
using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class FinalizeAttemptsCommandHandler(
    IGenericRepository<QuizAttempt> repository,
    ICurrentUserService currentUser) : IRequestHandler<FinalizeAttemptsCommand, RequestResponse<int>>
{
    public async Task<RequestResponse<int>> Handle(FinalizeAttemptsCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var userId = currentUser.UserId;
        var studentId = Guid.Empty;
        var manual = userId is not null;

        if (request.AttemptId == Guid.Empty || (manual && !request.AttemptId.HasValue))
            return RequestResponse<int>.Fail(Error.Validation("Attempt.InvalidId", "AttemptId is required for manual submission."));

        if (manual && (!Guid.TryParse(userId, out studentId) || studentId == Guid.Empty))
            return RequestResponse<int>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

        var attempts = repository.GetAll().Where(a => a.Status == AttemptStatus.InProgress);

        if (request.AttemptId is Guid attemptId)
            attempts = attempts.Where(a => a.Id == attemptId);

        // The same command supports manual submission and automatic expiry.
        // Background jobs have no authenticated user and may close only overdue attempts.
        attempts = manual
            ? attempts.Where(a => a.StudentId == studentId)
            : attempts.Where(a => a.Deadline <= now);

        var graded = attempts.Where(a => a.AttemptQuestions.Any())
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
                // Score in hundredths; preserve the existing midpoint-to-even rounding.
                Score = (x.Scaled / x.Total +
                    (2L * (x.Scaled % x.Total) > x.Total ||
                     (2L * (x.Scaled % x.Total) == x.Total &&
                      (x.Scaled / x.Total) % 2L != 0L) ? 1L : 0L)) / 100m
            });

        var updated = await graded.ExecuteUpdateAsync(s => s
            .SetProperty(x => x.Attempt.Status, x => x.Attempt.Deadline <= now ? AttemptStatus.TimedOut : AttemptStatus.Submitted)
            .SetProperty(x => x.Attempt.SubmittedAt, x => (DateTime?)(x.Attempt.Deadline <= now ? x.Attempt.Deadline : now))
            .SetProperty(x => x.Attempt.Score, x => (decimal?)x.Score)
            .SetProperty(x => x.Attempt.Passed, x => (bool?)(x.Score >= x.Attempt.PassScoreSnapshot))
            .SetProperty(x => x.Attempt.UpdatedAt, now)
            .SetProperty(x => x.Attempt.UpdatedBy, userId ?? AuditActors.System), cancellationToken);

        // A background job is idempotent: nothing eligible is a successful no-op.
        if (!manual || updated > 0)
            return RequestResponse<int>.OK(updated);

        // Only unsuccessful manual submissions need a read to return the correct HTTP error.
        var attempt = await repository.GetAllAsNoTracking()
            .Where(a => a.Id == request.AttemptId)
            .Select(a => new { a.StudentId, a.Status, HasQuestions = a.AttemptQuestions.Any() })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return RequestResponse<int>.Fail(Error.NotFound("Attempt.NotFound", "The attempt was not found."));
        if (attempt.StudentId != studentId)
            return RequestResponse<int>.Fail(Error.Forbidden("Attempt.Forbidden", "This attempt belongs to another student."));
        if (attempt.Status is AttemptStatus.Submitted or AttemptStatus.TimedOut)
            return RequestResponse<int>.OK(0);
        if (attempt.Status == AttemptStatus.Cancelled)
            return RequestResponse<int>.Fail(Error.Conflict("Attempt.Cancelled", "A cancelled attempt cannot be submitted."));
        if (!attempt.HasQuestions)
            return RequestResponse<int>.Fail(Error.Conflict("Attempt.NoQuestions", "The attempt has no questions to grade."));

        return RequestResponse<int>.Fail(Error.Conflict("Attempt.FinalizationConflict", "The attempt was not finalized. Please retry."));
    }
}
