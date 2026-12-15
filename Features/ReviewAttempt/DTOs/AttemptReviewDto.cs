namespace exam_system.Features.ReviewAttempt.DTOs
{
    public class AttemptReviewDto
    {
        public int TotalQuestions { get; set; }

        public int AnsweredCount { get; set; }

        public int UnansweredCount { get; set; }

        public List<AttemptQuestionReviewDto> Questions { get; set; }
    }
}
