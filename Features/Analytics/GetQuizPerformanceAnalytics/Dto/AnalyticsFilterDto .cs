namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto
{
    public record AnalyticsFilterDto(
    Guid? DiplomaId,
    DateTimeOffset? From,
    DateTimeOffset? To);
}
