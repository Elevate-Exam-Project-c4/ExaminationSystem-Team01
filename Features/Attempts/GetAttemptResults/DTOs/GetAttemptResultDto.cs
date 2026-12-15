using exam_system.Domain.Enums;

namespace exam_system.Features.Attempts.GetAttemptResults.DTOs
{
    public class GetAttemptResultDto
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;      // snapshot title
        public AttemptStatus Status { get; set; }
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public decimal PassScore { get; set; }                     // original pass threshold (snapshot)
        public int TotalQuestions { get; set; }
        public int AnsweredCount { get; set; }
        public int UnansweredCount { get; set; }
        public int CorrectCount { get; set; }                      // an aggregate only: says nothing about WHICH questions
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? BestScore { get; set; }                    // best finalized score of this student on this quiz
        public DateTime ReviewReleaseAt { get; set; }              // Quiz.EndDate + DurationMinutes (fixed per quiz)

        // ---- the detailed review: null until it is released ----
        public bool IsReviewAvailable { get; set; }
        public ReviewLockReason? ReviewLockReason { get; set; }
        public IReadOnlyList<ReviewQuestionDto>? Review { get; set; }
    }
    public enum ReviewLockReason
    {
        BeforeReleaseTime,            // now is before Quiz.EndDate + DurationMinutes
        AttemptsPendingFinalization   // release time reached, but some attempt on the quiz is still not finalized
    }
}
