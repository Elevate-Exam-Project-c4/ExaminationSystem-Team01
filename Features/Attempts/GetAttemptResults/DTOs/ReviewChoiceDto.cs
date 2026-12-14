namespace exam_system.Features.Attempts.GetAttemptResults.DTOs
{
    public class ReviewChoiceDto
    {
        public Guid ChoiceId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }
    }
}
