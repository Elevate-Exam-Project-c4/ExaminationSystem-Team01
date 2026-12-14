using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class EnrolledDiplomaProgressViewModel
    {
        public Guid DiplomaId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PublishedQuizCount { get; set; }
        public int AttemptedCount { get; set; }
        public int PassedCount { get; set; }
        public bool IsComplete { get; set; }
        public IReadOnlyList<QuizProgressViewModel> Quizzes { get; set; } = [];

        public static EnrolledDiplomaProgressViewModel FromDto(EnrolledDiplomaProgressDto d) => new ()
        {
            DiplomaId = d.DiplomaId,
            Title = d.Title,
            PublishedQuizCount = d.PublishedQuizCount,
            AttemptedCount = d.AttemptedCount,
            PassedCount = d.PassedCount,
            IsComplete = d.IsComplete,
            Quizzes = d.Quizzes.Select(QuizProgressViewModel.FromDto).ToList()
        };
    }
}
