namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto
{
    public record DiplomaAverageScoreDto(
    Guid DiplomaId,
    string DiplomaTitle,
    int AttemptCount,
    decimal AverageScore);
}
