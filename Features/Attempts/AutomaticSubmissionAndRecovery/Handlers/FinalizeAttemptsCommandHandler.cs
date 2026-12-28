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

public class FinalizeAttemptsCommandHandler : IRequestHandler<FinalizeAttemptsCommand, RequestResponse<int>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly ICurrentUserService _currentUser;

    public FinalizeAttemptsCommandHandler(IGenericRepository<QuizAttempt> attemptRepository, ICurrentUserService currentUser)
    {
        _attemptRepository = attemptRepository;
        _currentUser = currentUser;
    }

    public async Task<RequestResponse<int>> Handle(FinalizeAttemptsCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var userId = _currentUser.UserId;

        var manual = !request.SystemExecution && userId is not null;
        var studentId = Guid.Empty;

        if (request.AttemptId == Guid.Empty || (manual && request.AttemptId is null))
            return RequestResponse<int>.Fail(Error.Validation("Attempt.InvalidId", "AttemptId is required."));

        if (request.QuizId == Guid.Empty)
            return RequestResponse<int>.Fail(Error.Validation("Quiz.InvalidId", "QuizId is required."));

        if (request.QuizId is not null && request.AttemptId is not null)
            return RequestResponse<int>.Fail(Error.Validation("Attempt.ScopeConflict", "A finalization is scoped to one attempt or to one quiz, not both."));

        if (request.SystemExecution && request.QuizId is null)
            return RequestResponse<int>.Fail(Error.Validation("Attempt.ScopeRequired", "A system-scoped finalization must be limited to one quiz."));

        if (manual && (!Guid.TryParse(userId, out studentId) || studentId == Guid.Empty))
            return RequestResponse<int>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

        var attempts = _attemptRepository.GetAll()
            .Where(a => a.Status == AttemptStatus.InProgress);

        if (request.AttemptId is Guid attemptId)
            attempts = attempts.Where(a => a.Id == attemptId);

        if (request.QuizId is Guid quizId)
            attempts = attempts.Where(a => a.QuizId == quizId);

        attempts = manual
            ? attempts.Where(a => a.StudentId == studentId)
            : attempts.Where(a => a.Deadline <= now);

        var graded = attempts
            .Where(a => a.AttemptQuestions.Any())
            .Select(a => new
            {
                Attempt = a,
                Score = Math.Round(100m * a.AttemptQuestions.Count(q =>
                        q.Answer != null && q.AttemptQuestionChoices.Any(c =>
                            c.IsCorrect && c.ChoiceId == q.Answer.SelectedChoiceId))
                    / a.AttemptQuestions.Count(), 2)
            });

        var updated = await graded.ExecuteUpdateAsync(s => s
            .SetProperty(x => x.Attempt.Status, x => x.Attempt.Deadline <= now ? AttemptStatus.TimedOut : AttemptStatus.Submitted)
            .SetProperty(x => x.Attempt.SubmittedAt, x => (DateTime?)(x.Attempt.Deadline <= now ? x.Attempt.Deadline : now))
            .SetProperty(x => x.Attempt.Score, x => (decimal?)x.Score)
            .SetProperty(x => x.Attempt.Passed, x => (bool?)(x.Score >= x.Attempt.PassScoreSnapshot))
            .SetProperty(x => x.Attempt.UpdatedAt, now)
            .SetProperty(x => x.Attempt.UpdatedBy, manual ? userId : AuditActors.System), cancellationToken);

        if (!manual || updated > 0)
            return RequestResponse<int>.OK(updated);

        var attempt = await _attemptRepository.GetAllAsNoTracking()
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
