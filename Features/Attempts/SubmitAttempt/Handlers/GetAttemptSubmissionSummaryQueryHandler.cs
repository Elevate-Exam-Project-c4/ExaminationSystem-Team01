using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers;


public  class GetAttemptSubmissionSummaryQueryHandler : IRequestHandler<GetAttemptSubmissionSummaryQuery, RequestResponse<AttemptSubmissionSummaryDto>>
{
    private static readonly AttemptStatus[] FinalizedStatuses = [AttemptStatus.Submitted, AttemptStatus.TimedOut];

    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly ICurrentUserService _currentUser;

    public GetAttemptSubmissionSummaryQueryHandler(
        IGenericRepository<QuizAttempt> attemptRepository,
        ICurrentUserService currentUser)
    {
        _attemptRepository = attemptRepository;
        _currentUser = currentUser;
    }

    public async Task<RequestResponse<AttemptSubmissionSummaryDto>> Handle(
        GetAttemptSubmissionSummaryQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
        {
            return RequestResponse<AttemptSubmissionSummaryDto>.Fail(
                Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));
        }


        var attempt = await _attemptRepository.GetAllAsNoTracking()
            .IgnoreQueryFilters()
            .Where(a => a.Id == request.AttemptId && a.StudentId == studentId && !a.IsDeleted)
            .Select(a => new
            {
                a.Id,
                a.QuizId,
                a.Status,
                a.Score,
                a.Passed,
                a.PassScoreSnapshot,
                a.SubmittedAt,
                QuizEndDate = a.Quiz.EndDate,
                QuizDurationMinutes = a.Quiz.DurationMinutes,
                TotalQuestions = a.AttemptQuestions.Count(aq => !aq.IsDeleted),
                AnsweredQuestions = a.AttemptQuestions.Count(aq =>
                    !aq.IsDeleted && aq.Answer != null && aq.Answer.SelectedChoiceId != null),
                BestFinalizedScore = a.Student.Attempts
                    .Where(other => !other.IsDeleted
                                    && other.QuizId == a.QuizId
                                    && (other.Status == AttemptStatus.Submitted
                                        || other.Status == AttemptStatus.TimedOut))
                    .Max(other => (decimal?)other.Score),
          
                HasOpenAttemptOnQuiz = a.Quiz.Attempts.Any(other =>
                    !other.IsDeleted && other.Status == AttemptStatus.InProgress)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
        {
            return RequestResponse<AttemptSubmissionSummaryDto>.Fail( Error.NotFound("Attempt.NotFound", $"Attempt with id '{request.AttemptId}' was not found."));
        }

        if (!FinalizedStatuses.Contains(attempt.Status)
            || attempt.Score is null
            || attempt.Passed is null
            || attempt.SubmittedAt is null)
        {
            return RequestResponse<AttemptSubmissionSummaryDto>.Fail(
                Error.Conflict("Attempt.NotFinalized", "The attempt has not been finalized yet."));
        }

        var reviewReleaseAt = DateTime.SpecifyKind(attempt.QuizEndDate, DateTimeKind.Utc)
            .AddMinutes(attempt.QuizDurationMinutes);

        var detailedReviewAvailable = DateTime.UtcNow >= reviewReleaseAt && !attempt.HasOpenAttemptOnQuiz;

        var answered = attempt.AnsweredQuestions;

        return RequestResponse<AttemptSubmissionSummaryDto>.OK(new AttemptSubmissionSummaryDto(
            AttemptId: attempt.Id,
            Status: attempt.Status,
            Score: attempt.Score.Value,
            Passed: attempt.Passed.Value,
            PassThreshold: attempt.PassScoreSnapshot,
            TotalQuestions: attempt.TotalQuestions,
            AnsweredQuestions: answered,
            UnansweredQuestions: attempt.TotalQuestions - answered,
            SubmittedAt: DateTime.SpecifyKind(attempt.SubmittedAt.Value, DateTimeKind.Utc),
            BestFinalizedScore: attempt.BestFinalizedScore,
            DetailedReviewAvailable: detailedReviewAvailable,
            ReviewReleaseAt: reviewReleaseAt));
    }
}