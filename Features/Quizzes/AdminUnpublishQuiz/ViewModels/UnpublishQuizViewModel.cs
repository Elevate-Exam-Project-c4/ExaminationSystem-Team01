using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.ViewModels;

public sealed record UnpublishQuizViewModel(
    Guid QuizId,
    QuizStatus Status,
    DateTime? PublishedAt,
    bool AlreadyDraft)
{
    public static UnpublishQuizViewModel FromDto(UnpublishQuizResultDto dto) => new(
        QuizId: dto.QuizId,
        Status: dto.Status,
        PublishedAt: dto.PublishedAt,
        AlreadyDraft: dto.AlreadyDraft);
}
