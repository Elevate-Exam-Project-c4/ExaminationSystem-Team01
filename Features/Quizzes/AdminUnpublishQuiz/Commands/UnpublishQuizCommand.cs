using exam_system.Features.Quizzes.AdminUnpublishQuiz.Enums;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;

public sealed record UnpublishQuizCommand(Guid QuizId) : IRequest<RequestResponse<QuizUnpublishOutcome>>;

