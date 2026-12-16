namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto
{
    public record AggregateStudentActivityFilterDto(
    Guid? DiplomaId,
    DateTimeOffset? From,
    DateTimeOffset? To);
}
