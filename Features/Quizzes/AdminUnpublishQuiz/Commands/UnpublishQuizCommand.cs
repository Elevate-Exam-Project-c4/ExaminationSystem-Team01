using exam_system.Features.Shared.Results;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;

public sealed record UnpublishQuizCommand(Guid QuizId) : IRequest<RequestResponse<UnpublishQuizResultDto>>;
