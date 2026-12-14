using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class DashboardViewModel
    {
        public int FinalizedAttemptsCount { get; set; }
        public decimal AverageScore { get; set; }
        public decimal PassRate { get; set; }
        public long TimeSpentSeconds { get; set; }
        public IReadOnlyList<EnrolledDiplomaProgressViewModel> EnrolledDiplomas { get; set; }
         = [];
        public IReadOnlyList<RecentAttemptViewModel> RecentAttempts { get; set; } = [];

        public static DashboardViewModel FromDto(DashboardDto d) => new()
        {
            FinalizedAttemptsCount = d.FinalizedAttemptsCount,
            AverageScore = d.AverageScore,
            PassRate = d.PassRate,
            TimeSpentSeconds = d.TimeSpentSeconds,
            EnrolledDiplomas = d.EnrolledDiplomas.Select(EnrolledDiplomaProgressViewModel.FromDto).ToList(),
            RecentAttempts = d.RecentAttempts.Select(RecentAttemptViewModel.FromDto).ToList()
        };
    }
}
