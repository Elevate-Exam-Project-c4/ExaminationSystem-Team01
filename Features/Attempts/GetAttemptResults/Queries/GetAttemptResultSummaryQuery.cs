using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptResults.Queries
{
    public record GetAttemptResultSummaryQuery(Guid AttemptId) : IRequest<RequestResponse<GetAttemptResultDto>> 
    {
    }
}
