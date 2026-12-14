using exam_system.Domain.Enums;

namespace exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs
{
    public class RecentAttemptDto
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public AttemptStatus Status { get; set; }
        public decimal? Score { get; set; }
        public bool? Passed { get; set; } // null when in progress
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}
