namespace exam_system.Features.Diplomas.GetStudentDashboard.DTOs
{
    public class EnrolledDiplomaProgressDto
    {
        public Guid DiplomaId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PublishedQuizCount { get; set; }
        public int AttemptedCount { get; set; }
        public int PassedCount { get; set; }
        public bool IsComplete { get; set; }
        public IReadOnlyList<QuizProgressDto> Quizzes { get; set; } = [];

    }
}
