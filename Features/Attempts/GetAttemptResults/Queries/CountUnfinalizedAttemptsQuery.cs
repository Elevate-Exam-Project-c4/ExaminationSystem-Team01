using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptResults.Queries
{
    public record CountUnfinalizedAttemptsQuery(Guid QuizId) : IRequest<RequestResponse<int>>
    {
    }
}
