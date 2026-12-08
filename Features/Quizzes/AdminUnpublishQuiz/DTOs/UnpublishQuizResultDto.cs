using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;

public sealed record UnpublishQuizResultDto(
    Guid QuizId,
    QuizStatus Status,
    DateTime? PublishedAt,
    bool AlreadyDraft);
