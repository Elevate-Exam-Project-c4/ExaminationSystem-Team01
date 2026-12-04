using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;

public record QuizListItemDto(
    Guid Id,
    Guid DiplomaId,
    string Title,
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
    bool IsSettingsLocked,
    DateTime CreatedAt);

