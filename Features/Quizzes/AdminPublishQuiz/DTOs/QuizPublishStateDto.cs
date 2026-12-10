using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;

public sealed record QuizPublishStateDto(
    Guid QuizId,
    QuizStatus Status,
    QuizAvailability? Availability,
    DateTime? PublishedAt,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool HasInProgressAttempts);
