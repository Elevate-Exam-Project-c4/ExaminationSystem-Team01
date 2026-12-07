using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;

public record QuizDetailDto(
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
    QuizStatus Status,
    QuizAvailability? Availability,
    DateTime? PublishedAt,
    int QuestionCount,
    int AttemptCount,
    bool HasInProgressAttempts,
    bool IsSettingsLocked,
    DateTime CreatedAt,
    DateTime UpdatedAt);

