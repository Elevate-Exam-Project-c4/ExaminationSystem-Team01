using exam_system.Domain.Enums;

namespace exam_system.Features.ReviewAttempt.ViewModels
{
    public class ReviewQuestionViewModel
    {
        public Guid QuestionId { get; set; }
        public QuestionAnswerStatus IsAnswered { get; set; }
        public int QuestionNumber { get; set; }
    }
}
