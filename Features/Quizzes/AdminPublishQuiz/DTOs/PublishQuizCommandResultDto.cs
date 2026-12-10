using exam_system.Features.Quizzes.AdminPublishQuiz.Enums;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.DTOs
{
    public sealed record PublishQuizCommandResultDto(QuizPublishOutcome Outcome, DateTime? PublishedAt);
}
