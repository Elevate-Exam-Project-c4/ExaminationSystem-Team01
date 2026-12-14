using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.ViewModel
{
    public class AggregateStudentActivityAnalyticsViewModel
    {
        public IReadOnlyList<DiplomaAverageScoreDto> AverageScoresByDiploma { get; set; } = new List<DiplomaAverageScoreDto>();
        public IReadOnlyList<DailyAttemptCountDto> DailyAttemptCounts { get; set; } = new List<DailyAttemptCountDto>();
    }
}
