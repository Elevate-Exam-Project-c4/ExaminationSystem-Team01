using exam_system.Features.QuizAttempts.GetQuizAttemptById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.QuizAttempts.GetQuizAttemptById.Queries
{
    public record GetQuizAttemptByIdQuery(Guid attemptId) : IRequest<RequestResponse<GetQuizAttemptByIdDTO>>
    {
    }
}
