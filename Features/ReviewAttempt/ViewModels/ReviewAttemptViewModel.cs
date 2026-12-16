using exam_system.Features.ReviewAttempt.DTOs;

namespace exam_system.Features.ReviewAttempt.ViewModels
{
    public class ReviewAttemptViewModel
    {
        public int TotalQuestions { get; set; }

        public int AnsweredCount { get; set; }

        public int UnansweredCount { get; set; }

        public List<ReviewQuestionViewModel> Questions { get; set; }
    }
}
