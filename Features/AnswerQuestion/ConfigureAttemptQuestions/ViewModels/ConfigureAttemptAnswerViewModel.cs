namespace exam_system.Features.AnswerQuestion.ConfigureAttemptQuestions.ViewModels
{
    public class ConfigureAttemptAnswerViewModel
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid? SelectedChoiceId { get; set; }
    }
}
