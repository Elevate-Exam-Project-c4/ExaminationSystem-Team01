namespace exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.DTOs
{
    public class GetQuizQuestionsByIdDTO
    {
        public Guid QuizId { get; set; }
        public Guid QuestionId { get; set; }
        public int OrderIndex { get; set; }
    }
}
