using exam_system.Domain.Enums;

namespace exam_system.Features.Attempts.GetAttemptHistory.DTOs
{
    public class AttemptHistoryItemDto
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;     // snapshot title, so retired quizzes still show
        public AttemptStatus Status { get; set; }
        public decimal? Score { get; set; }                       // this attempt's own score; null while in progress
        public bool? Passed { get; set; }                         // null while in progress
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }                // null while in progress
        public DateTime Deadline { get; set; }
        public bool CanResume { get; set; }                       // in progress AND the personal Deadline is still in the future
        public decimal? QuizBestScore { get; set; }               // best FINALIZED score on this quiz: a separate field from Score
        public DateTime ReviewReleaseAt { get; set; }             // Quiz.EndDate + DurationMinutes
        public bool IsReviewAvailable { get; set; }               // finalized, release time reached, no attempt on the quiz still pending
    }
}
