using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class QuizProgressViewModel
    {
        public Guid QuizId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal? BestScore { get; set; }
        public bool IsPassed { get; set; }

        public static QuizProgressViewModel FromDto(QuizProgressDto q) => new()
        {
            QuizId = q.QuizId,
            Title = q.Title,
            BestScore = q.BestScore,
            IsPassed = q.IsPassed
        };
    }
}
