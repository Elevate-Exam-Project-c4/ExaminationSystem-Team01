using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.ViewModels;

public sealed class UpdateQuizRequestViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DurationMinutes { get; set; }
    public decimal? PassScore { get; set; }
    public int? MaxAttempts { get; set; }

    public UpdateQuizDto ToDto() => new()
    {
        Title = Title,
        Instructions = Instructions,
        StartDate = StartDate,
        EndDate = EndDate,
        DurationMinutes = DurationMinutes,
        PassScore = PassScore,
        MaxAttempts = MaxAttempts
    };
}

