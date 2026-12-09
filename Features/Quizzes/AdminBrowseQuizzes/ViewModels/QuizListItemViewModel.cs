using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Shared;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.ViewModels;

public record QuizListItemViewModel(
    Guid Id,
    Guid DiplomaId,
    string Title,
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
    bool IsSettingsLocked,
    DateTime CreatedAt)
{
    public static QuizListItemViewModel FromDto(QuizListItemDto dto) => new(
        Id: dto.Id,
        DiplomaId: dto.DiplomaId,
        Title: dto.Title,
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
        IsSettingsLocked: dto.IsSettingsLocked,
        CreatedAt: dto.CreatedAt);

    public static PaginatedResult<QuizListItemViewModel> FromPagedDto(PaginatedResult<QuizListItemDto> pagedDto) => new()
    {
        Items = [.. pagedDto.Items.Select(FromDto)],
        PageNumber = pagedDto.PageNumber,
        PageSize = pagedDto.PageSize,
        TotalCount = pagedDto.TotalCount
    };
}

