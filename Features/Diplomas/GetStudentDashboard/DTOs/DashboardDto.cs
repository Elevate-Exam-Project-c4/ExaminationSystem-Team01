using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.DTOs
{
    public class DashboardDto
    {
        public int FinalizedAttemptsCount { get; set; }
        public decimal AverageScore { get; set; }
        public decimal PassRate { get; set; }
        public long TimeSpentSeconds { get; set; }
        public IReadOnlyList<EnrolledDiplomaProgressDto> EnrolledDiplomas { get; set; }
         = [];
        public IReadOnlyList<RecentAttemptDto> RecentAttempts { get; set; } = [];
    }
}
