namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.ViewModels
{
    public class AddQuestionToQuizViewModel
    {
        public Guid QuizId { get; set; }
        public Guid QuestionId { get; set; }
        public int QuestionOrder { get; set; }
    }
}
