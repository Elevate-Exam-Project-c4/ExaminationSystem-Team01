namespace exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs
{
    public class AttemptStatsDto
    {
        public int FinalizedAttemptsCount { get; set; }
        public int PassedAttemptsCount { get; set; }
        public decimal AverageScore { get; set; }
        public decimal PassRate { get; set; } // [0, 100]
        public long TimeSpentSeconds { get; set; }
        public IReadOnlyList<RecentAttemptDto> RecentAttempts { get; set; }
         = [];
    }
}
