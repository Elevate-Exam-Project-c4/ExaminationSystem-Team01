using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class RecentAttemptViewModel
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal? Score { get; set; }
        public bool? Passed { get; set; } // null when in progress
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public static RecentAttemptViewModel FromDto(RecentAttemptDto a) => new()
        {
            AttemptId = a.AttemptId,
            QuizId = a.QuizId,
            QuizTitle = a.QuizTitle,
            Status = a.Status.ToString(),
            Score = a.Score,
            Passed = a.Passed,
            StartTime = a.StartTime,
            SubmittedAt = a.SubmittedAt
        };
    }
}
