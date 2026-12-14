namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs
{
    public class ReOrderedQuizQuestionDTO
    {
        public Guid QuizId { get; set; }
        public Guid QuestionId { get; set; }
        public int OrderIndex { get; set; }
    }
}
