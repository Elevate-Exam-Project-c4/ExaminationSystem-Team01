using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;

public record PublishQuizOrchestratorCommand(Guid QuizId) : IRequest<RequestResponse<PublishQuizOrchestratorResultDto>>;
