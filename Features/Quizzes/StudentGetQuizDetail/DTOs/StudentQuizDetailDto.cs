using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.DTOs;

public sealed record StudentQuizDetailDto(
    Guid Id,
    Guid DiplomaId,
    string DiplomaTitle,
    string Title,
    string? Instructions,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    int QuestionCount,
    decimal PassScore,
    int? MaxAttempts,
    int? RemainingAttempts,
    bool IsEnrolled,
    Guid? ActiveAttemptId,
    QuizAvailability? Availability,
    DateTime ServerTimeUtc
);
