using exam_system.Domain.Enums;

namespace exam_system.Features.Questions.UpdateQuestions.ViewModels
{
    public class UpdateQuestionViewModel
    {
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public QuestionStatus Status { get; set; }
    }
}
