namespace exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.DTOs
{
    public class GetAllQuizQuestionsDTO
    {
        public Guid QuizId { get; set; }
        public Guid QuestionId { get; set; }
        public int OrderIndex { get; set; }
    }
}
