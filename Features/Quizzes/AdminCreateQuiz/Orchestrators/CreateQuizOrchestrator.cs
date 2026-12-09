using exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
public record CreateQuizOrchestratorCommand(Guid DiplomaId, CreateQuizDto Request): IRequest<RequestResponse<Guid>>;