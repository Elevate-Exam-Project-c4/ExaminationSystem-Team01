namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto
{
    public record QuizPerformanceAnalyticsDto(
    int TotalAttempts,
    IReadOnlyList<QuizPassRateDto> QuizPassRates,
    IReadOnlyList<WeakQuestionDto> WeakQuestions);

}
