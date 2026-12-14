namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto
{
    public record AggregateStudentActivityAnalyticsDto(
    IReadOnlyList<DiplomaAverageScoreDto> AverageScoresByDiploma,
    IReadOnlyList<DailyAttemptCountDto> DailyAttemptCounts);
}
