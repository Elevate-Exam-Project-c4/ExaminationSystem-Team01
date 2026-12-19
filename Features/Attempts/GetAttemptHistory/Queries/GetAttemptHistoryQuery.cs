using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptHistory.Queries
{
    public record GetAttemptHistoryQuery(PaginationRequest Pagination) : IRequest<RequestResponse<PaginatedResult<AttemptHistoryItemDto>>>
    {
    }
}
