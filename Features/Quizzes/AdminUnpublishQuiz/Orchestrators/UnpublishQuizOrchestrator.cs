using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;

public sealed record UnpublishQuizOrchestratorCommand(Guid QuizId) : IRequest<RequestResponse<UnpublishQuizResultDto>>;
