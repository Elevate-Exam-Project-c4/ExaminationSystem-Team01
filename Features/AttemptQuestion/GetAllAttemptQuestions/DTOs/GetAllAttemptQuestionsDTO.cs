namespace exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.DTOs
{
    public class GetAllAttemptQuestionsDTO
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public int OrderIndex { get; set; }
    }
}
