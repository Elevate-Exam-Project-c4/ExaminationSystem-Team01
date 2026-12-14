using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared.Results;
using Microsoft.EntityFrameworkCore;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public  class GetAttemptSubmissionSummaryQueryHandler: IRequestHandler<GetAttemptSubmissionSummaryQuery, RequestResponse<AttemptSubmissionSummaryDto>>
    {
        private static readonly AttemptStatus[] FinalizedStatuses =[AttemptStatus.Submitted, AttemptStatus.TimedOut];

        private readonly IGenericRepository<QuizAttempt> _attemptRepository;
        private readonly IGenericRepository<Quiz> _quizRepository;
        private readonly ICurrentUserService _currentUser;

        public GetAttemptSubmissionSummaryQueryHandler(
            IGenericRepository<QuizAttempt> attemptRepository,
            IGenericRepository<Quiz> quizRepository,
            ICurrentUserService currentUser)
        {
            _attemptRepository = attemptRepository;
            _quizRepository = quizRepository;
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

            // Ownership is part of the filter: another student's attempt is indistinguishable from a missing one.
            var attempt = await _attemptRepository.GetAllAsNoTracking()
                .Where(a => a.Id == request.AttemptId && a.StudentId == studentId)
                .Select(a => new
                {
                    a.Id,
                    a.QuizId,
                    a.Status,
                    a.Score,
                    a.Passed,
                    a.PassScoreSnapshot,
                    a.SubmittedAt,
                    TotalQuestions = a.AttemptQuestions.Count,
                    AnsweredQuestions = a.AttemptQuestions.Count(aq =>
                        aq.Answer != null && aq.Answer.SelectedChoiceId != null),
                    // Best finalized score for this student on this quiz, this attempt included.
                    BestFinalizedScore = a.Student.Attempts
                        .Where(other => other.QuizId == a.QuizId
                                        && (other.Status == AttemptStatus.Submitted
                                            || other.Status == AttemptStatus.TimedOut))
                        .Max(other => (decimal?)other.Score)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (attempt is null)
            {
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(
                    Error.NotFound("Attempt.NotFound", $"Attempt with id '{request.AttemptId}' was not found."));
            }

            if (!FinalizedStatuses.Contains(attempt.Status)
                || attempt.Score is null
                || attempt.Passed is null
                || attempt.SubmittedAt is null)
            {
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(
                    Error.Conflict("Attempt.NotFinalized", "The attempt has not been finalized yet."));
            }

            // Read without the soft-delete filter: an attempt stays readable after its quiz is removed.
            var quiz = await _quizRepository.GetAllAsNoTracking().IgnoreQueryFilters()
                .Where(q => q.Id == attempt.QuizId)
                .Select(q => new { q.EndDate, q.DurationMinutes })
                .FirstOrDefaultAsync(cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<AttemptSubmissionSummaryDto>.Fail(
                    Error.Unexpected("Quiz.NotFound", $"Quiz with id '{attempt.QuizId}' was not found."));
            }

            // EXAM-23 release: never earlier than EndDate + DurationMinutes.
            var reviewReleaseAt = DateTime.SpecifyKind(quiz.EndDate, DateTimeKind.Utc)
                .AddMinutes(quiz.DurationMinutes);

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
                DetailedReviewAvailable: DateTime.UtcNow >= reviewReleaseAt,
                ReviewReleaseAt: reviewReleaseAt));
        }
    }
}
