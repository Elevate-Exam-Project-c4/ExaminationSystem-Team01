using exam_system.Features.Quizzes.Shared;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;

public sealed class CreateQuizDto
{
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DurationMinutes { get; set; }
    public decimal? PassScore { get; set; } = QuizSettingsValidatorExtensions.DefaultPassScore;
    public int? MaxAttempts { get; set; }
}

