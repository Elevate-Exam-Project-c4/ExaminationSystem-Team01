using exam_system.Domain.Enums;

namespace exam_system.Features.ReviewAttempt.DTOs
{
    public class AttemptQuestionReviewDto
    {
        public Guid QuestionId { get; set; }
        public int QuestionNumber { get; set; }
        public QuestionAnswerStatus IsAnswered { get; set; }
    }
}
