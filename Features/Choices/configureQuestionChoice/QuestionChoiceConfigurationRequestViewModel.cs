namespace exam_system.Features.Choices.configureQuestionChoice
{
    public class QuestionChoiceConfigurationRequestViewModel
    {
        public IReadOnlyList<Guid> ChoiceIds { get; set; }
        public Guid CorrectChoiceId { get; set; }
    }
}
