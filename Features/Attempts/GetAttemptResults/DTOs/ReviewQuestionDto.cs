namespace exam_system.Features.Attempts.GetAttemptResults.DTOs
{
    public class ReviewQuestionDto
    {
        public int Number { get; set; }                    // 1-based position in this attempt's fixed order
        public Guid QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool IsAnswered { get; set; }               // false = blank (counts as incorrect)
        public bool IsCorrect { get; set; }
        public IReadOnlyList<ReviewChoiceDto> Choices { get; set; } = [];
    }
}
