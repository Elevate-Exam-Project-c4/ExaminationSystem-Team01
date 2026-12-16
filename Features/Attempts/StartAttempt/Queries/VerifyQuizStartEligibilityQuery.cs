using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries;

public sealed record VerifyQuizStartEligibilityQuery(
    Guid StudentId,
    Guid QuizId,
    DateTime StartDate,
    DateTime EndDate,
    int? MaxAttempts
) : IRequest<RequestResponse>;
