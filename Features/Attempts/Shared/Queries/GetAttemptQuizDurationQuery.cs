using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.Shared.Queries;

public sealed record GetAttemptQuizDurationQuery(Guid QuizId) : IRequest<RequestResponse<int>>;
