using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;

public record QuizDetailViewModel(
    Guid Id,
    Guid DiplomaId,
    string DiplomaTitle,
    string Title,
    string? Instructions,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts,
    string Status,
    string? Availability,
    DateTime? PublishedAt,
    int QuestionCount,
    int AttemptCount,
    bool HasInProgressAttempts,
    bool IsSettingsLocked,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static QuizDetailViewModel FromDto(QuizDetailDto dto) => new(
        Id: dto.Id,
        DiplomaId: dto.DiplomaId,
        DiplomaTitle: dto.DiplomaTitle,
        Title: dto.Title,
        Instructions: dto.Instructions,
        StartDate: dto.StartDate,
        EndDate: dto.EndDate,
        DurationMinutes: dto.DurationMinutes,
        PassScore: dto.PassScore,
        MaxAttempts: dto.MaxAttempts,
        Status: dto.Status.ToString(),
        Availability: dto.Availability?.ToString(),
        PublishedAt: dto.PublishedAt,
        QuestionCount: dto.QuestionCount,
        AttemptCount: dto.AttemptCount,
        HasInProgressAttempts: dto.HasInProgressAttempts,
        IsSettingsLocked: dto.IsSettingsLocked,
        CreatedAt: dto.CreatedAt,
        UpdatedAt: dto.UpdatedAt);
}

