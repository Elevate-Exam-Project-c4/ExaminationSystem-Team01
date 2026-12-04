using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;

public record UpdateQuizOrchestratorCommand(Guid QuizId, UpdateQuizDto Request): IRequest<RequestResponse<bool>>;

