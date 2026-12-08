using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;

public sealed record FinalizeExpiredQuizAttemptsCommand(Guid QuizId, DateTime UtcNow) : IRequest<RequestResponse>;
