using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;

public sealed record PublishQuizOrchestratorResultDto(
    PublishQuizResultDto? PublishResult = null,
    QuizReadinessResultDto? Readiness = null);
