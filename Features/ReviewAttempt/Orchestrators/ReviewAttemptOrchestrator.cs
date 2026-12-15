using exam_system.Features.ReviewAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.ReviewAttempt.Queries
{
    public record ReviewAttemptOrchestrator(Guid attemptId) : IRequest<RequestResponse<AttemptReviewDto>>
    {
    }
}
