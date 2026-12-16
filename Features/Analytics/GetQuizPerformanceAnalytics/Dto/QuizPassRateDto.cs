namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto
{
    public record QuizPassRateDto(
     Guid QuizId,
     string QuizTitle,
     int TotalAttempts,
     int PassedAttempts,
     decimal PassRate);
}
