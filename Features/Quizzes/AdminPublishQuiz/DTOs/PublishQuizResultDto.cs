using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;

public record PublishQuizResultDto(
    Guid QuizId,
    QuizStatus Status,
    QuizAvailability? Availability,
    DateTime? PublishedAt,
    bool AlreadyPublished);

