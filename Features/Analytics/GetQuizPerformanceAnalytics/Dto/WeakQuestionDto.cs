namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto
{
    public record WeakQuestionDto(
    Guid QuestionId,
    string QuestionText,
    int TotalAppearances,
    int CorrectAnswers,
    decimal CorrectRate);
}
