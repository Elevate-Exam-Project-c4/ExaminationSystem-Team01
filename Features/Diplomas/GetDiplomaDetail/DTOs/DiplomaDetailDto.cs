namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs
{
    public class DiplomaDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsEnrolled { get; set; }
        public IReadOnlyList<QuizSummaryDto> Quizzes { get; set; } = [];
    }
}
