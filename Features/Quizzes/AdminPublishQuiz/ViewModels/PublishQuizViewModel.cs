using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.ViewModels;

public sealed record PublishQuizViewModel(
    Guid QuizId,
    QuizStatus Status,
    QuizAvailability? Availability,
    DateTime? PublishedAt,
    bool AlreadyPublished)
{
    public static PublishQuizViewModel FromDto(PublishQuizResultDto dto) => new(
        QuizId: dto.QuizId,
        Status: dto.Status,
        Availability: dto.Availability,
        PublishedAt: dto.PublishedAt,
        AlreadyPublished: dto.AlreadyPublished);
}

