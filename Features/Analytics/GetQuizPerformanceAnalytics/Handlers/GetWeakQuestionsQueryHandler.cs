using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Handlers
{
    public sealed class GetWeakQuestionsQueryHandler: IRequestHandler<GetWeakQuestionsQuery,RequestResponse<List<WeakQuestionDto>>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public GetWeakQuestionsQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<List<WeakQuestionDto>>> Handle(
            GetWeakQuestionsQuery request,
            CancellationToken cancellationToken)
        {
            var rows = await _attemptRepository.GetAllAsNoTracking().ApplyAnalyticsFilters(request.Filter)

                // Get every question appearance from finalized attempts.
                .SelectMany(a => a.AttemptQuestions.Where(q => !q.IsDeleted).Select(q => new
                {
                    q.QuestionId,
                    QuestionText = q.Text,

                    EffectiveSubmissionTime =a.Status == AttemptStatus.TimedOut? a.Deadline: a.SubmittedAt!.Value,

                    // Unanswered questions are incorrect.
                    IsCorrect =q.Answer != null && !q.Answer.IsDeleted && q.Answer.IsCorrect == true
                }))

                // Group shared questions across all quizzes.
                .GroupBy(q => q.QuestionId)

                .Select(g => new
                {
                    QuestionId = g.Key,

                    QuestionText = g.OrderByDescending(q =>q.EffectiveSubmissionTime)
                        .Select(q => q.QuestionText)
                        .FirstOrDefault(),

                    TotalAppearances = g.Count(),

                    CorrectAnswers = g.Count(q =>q.IsCorrect)
                })

                // Strictly less than 40%.
                .Where(q => q.CorrectAnswers * 100m < q.TotalAppearances * 40m)
                .ToListAsync(cancellationToken);

            var result = rows.Select(q => new WeakQuestionDto(
                    q.QuestionId,
                    q.QuestionText ?? string.Empty,
                    q.TotalAppearances,
                    q.CorrectAnswers,
                    Math.Round( q.CorrectAnswers * 100m /q.TotalAppearances,2)))
                .OrderBy(q => q.CorrectRate)
                .ToList();

            return RequestResponse<List<WeakQuestionDto>>.OK(result);
        }
    }
}
