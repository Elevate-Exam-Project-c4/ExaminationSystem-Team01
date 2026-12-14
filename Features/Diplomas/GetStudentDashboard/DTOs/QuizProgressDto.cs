namespace exam_system.Features.Diplomas.GetStudentDashboard.DTOs
{
    public class QuizProgressDto
    {
        public Guid QuizId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal? BestScore { get; set; }
        public bool IsPassed { get; set; }
    }
}
