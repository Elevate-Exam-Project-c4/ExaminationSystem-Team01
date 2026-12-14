using exam_system.Features.Shared;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.ViewModels
{
    public class ReOrderQuizQuestionsViewModel
    {
        public Guid QuizId { get; set; }

        public List<Guid> QuestionIds { get; set; } = [];

        public PaginationRequest PaginationRequest { get; set; } = new();
    }
}
