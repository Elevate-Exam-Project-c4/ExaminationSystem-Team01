namespace exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.DTOs
{
    public class AttemptQuestionChoiceDTO
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid ChoiceId { get; set; }
    }
}
