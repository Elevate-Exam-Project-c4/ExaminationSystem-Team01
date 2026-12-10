using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;

public sealed record HasActiveQuizAttemptsQuery(Guid QuizId) : IRequest<RequestResponse<bool>>;
