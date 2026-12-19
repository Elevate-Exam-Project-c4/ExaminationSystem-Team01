using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptResults.Handlers
{
    public class GetAttemptResultSummaryQueryHandler : IRequestHandler<GetAttemptResultSummaryQuery, RequestResponse<GetAttemptResultDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetAttemptResultSummaryQueryHandler(IGenericRepository<QuizAttempt> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<GetAttemptResultDto>> Handle(GetAttemptResultSummaryQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<GetAttemptResultDto>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var finalized = new[] { AttemptStatus.Submitted, AttemptStatus.TimedOut };

            // IgnoreQueryFilters: a finished attempt must stay viewable after its quiz is unpublished or soft-deleted.
            // Without it, reading a.Quiz joins the FILTERED quiz set and a deleted quiz would make the attempt vanish (404).
            // That also switches off the attempt's own soft-delete filter, hence the explicit !a.IsDeleted.
            var row = await _repository.GetAllAsNoTracking()
                .IgnoreQueryFilters()
                .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
                .Select(a => new
                {
                    a.Id,
                    a.StudentId,
                    a.QuizId,
                    a.Status,
                    a.QuizTitleSnapshot,
                    a.Score,
                    a.Passed,
                    a.PassScoreSnapshot,
                    a.StartTime,
                    a.SubmittedAt,
                    QuizEndDate = a.Quiz.EndDate,                 // locked after the first attempt, so this IS the original schedule
                    QuizDurationMinutes = a.Quiz.DurationMinutes,
                    // IgnoreQueryFilters also switched off the soft-delete filter of EVERY snapshot table
                    // (AttemptQuestion, AttemptQuestionChoice, AttemptAnswer), so each one is repeated explicitly.
                    TotalQuestions = a.AttemptQuestions.Count(q => !q.IsDeleted),
                    AnsweredCount = a.AttemptQuestions
                    .Count(q => !q.IsDeleted && q.Answer != null && !q.Answer.IsDeleted && q.Answer.SelectedChoiceId != null),
                    // Correctness comes from the attempt SNAPSHOT, never from the live catalog.
                    CorrectCount = a.AttemptQuestions
                    .Count(q => !q.IsDeleted && q.Answer != null && !q.Answer.IsDeleted && q.Answer.SelectedChoiceId != null
                             && q.AttemptQuestionChoices.Any(c => !c.IsDeleted && c.ChoiceId == q.Answer.SelectedChoiceId && c.IsCorrect)),
                    BestScore = a.Quiz.Attempts
                    .Where(x => x.StudentId == studentId && !x.IsDeleted && finalized.Contains(x.Status))
                    .Max(x => (decimal?)x.Score)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (row is null)
                return RequestResponse<GetAttemptResultDto>.Fail(Error.NotFound("Attempt.NotFound", "No Attempt with this id"));        // 404

            if (row.StudentId != studentId)
                return RequestResponse<GetAttemptResultDto>.Fail(Error.Forbidden("Attempt.Forbidden", "You are not authorized."));        // 403

            if (!finalized.Contains(row.Status))
                return RequestResponse<GetAttemptResultDto>.Fail(Error.Conflict("Attempt.NotFinalized", "The attempt has not been finalized yet, so no result is available."));    // 409: active attempts never expose results

            return RequestResponse<GetAttemptResultDto>.OK(new GetAttemptResultDto
            {
                AttemptId = row.Id,
                QuizId = row.QuizId,
                QuizTitle = row.QuizTitleSnapshot,
                Status = row.Status,
                Score = row.Score,
                Passed = row.Passed,
                PassScore = row.PassScoreSnapshot,
                TotalQuestions = row.TotalQuestions,
                AnsweredCount = row.AnsweredCount,
                UnansweredCount = row.TotalQuestions - row.AnsweredCount,
                CorrectCount = row.CorrectCount,
                StartTime = row.StartTime,
                SubmittedAt = row.SubmittedAt,
                BestScore = row.BestScore,
                ReviewReleaseAt = row.QuizEndDate.AddMinutes(row.QuizDurationMinutes)
            });
        }
    }
}
