namespace exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.DTOs
{
    public class GetAllAtemptAnswersDTO
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }

        public Guid? SelectedChoiceId { get; set; }
    }
}
