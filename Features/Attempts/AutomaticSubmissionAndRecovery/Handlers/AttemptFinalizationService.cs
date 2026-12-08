using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class AttemptFinalizationService : IAttemptFinalizationService
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAttemptAutoSubmissionScheduler _scheduler;

    public AttemptFinalizationService(
        IGenericRepository<QuizAttempt> attemptRepository,
        IUnitOfWork unitOfWork,
        IAttemptAutoSubmissionScheduler scheduler)
    {
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
        _scheduler = scheduler;
    }

    public async Task FinalizeExpiredAttemptsForStudentAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        var expiredAttempts = await _attemptRepository.GetAll()
            .Include(a => a.AttemptQuestions)
                .ThenInclude(aq => aq.AttemptQuestionChoices)
            .Include(a => a.AttemptQuestions)
                .ThenInclude(aq => aq.Answer)
            .Where(a => a.StudentId == studentId
                        && a.Status == AttemptStatus.InProgress
                        && a.Deadline <= utcNow)
            .ToListAsync(cancellationToken);

        if (expiredAttempts.Count == 0)
            return;

        foreach (var attempt in expiredAttempts)
        {
            ApplyTimeoutFinalization(attempt);
            _scheduler.CancelScheduledAutoSubmission(attempt.Id);
        }

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another concurrent request or background job already finalized the attempt.
        }
    }

    public async Task<bool> FinalizeExpiredAttemptAsync(Guid attemptId, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        var attempt = await _attemptRepository.GetAll()
            .Include(a => a.AttemptQuestions)
                .ThenInclude(aq => aq.AttemptQuestionChoices)
            .Include(a => a.AttemptQuestions)
                .ThenInclude(aq => aq.Answer)
            .FirstOrDefaultAsync(a => a.Id == attemptId, cancellationToken);

        if (attempt is null)
            return false;

        if (attempt.Status != AttemptStatus.InProgress)
        {
            _scheduler.CancelScheduledAutoSubmission(attempt.Id);
            return true;
        }

        var deadlineUtc = DateTime.SpecifyKind(attempt.Deadline, DateTimeKind.Utc);
        if (deadlineUtc > utcNow)
            return false;

        ApplyTimeoutFinalization(attempt);
        _scheduler.CancelScheduledAutoSubmission(attempt.Id);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Already finalized concurrently.
        }

        return true;
    }

    private static void ApplyTimeoutFinalization(QuizAttempt attempt)
    {
        var totalQuestions = attempt.AttemptQuestions.Count;
        var correctCount = 0;

        foreach (var aq in attempt.AttemptQuestions)
        {
            if (aq.Answer?.SelectedChoiceId is null)
                continue;

            var isCorrect = aq.AttemptQuestionChoices
                .Any(c => c.ChoiceId == aq.Answer.SelectedChoiceId && c.IsCorrect);

            aq.Answer.IsCorrect = isCorrect;
            if (isCorrect)
                correctCount++;
        }

        var score = totalQuestions == 0
            ? 0m
            : Math.Round((decimal)correctCount / totalQuestions * 100m, 2, MidpointRounding.AwayFromZero);

        attempt.Score = score;
        attempt.Passed = score >= attempt.PassScoreSnapshot;
        attempt.Status = AttemptStatus.TimedOut;
        attempt.SubmittedAt = DateTime.SpecifyKind(attempt.Deadline, DateTimeKind.Utc);
    }
}
