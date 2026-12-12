using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Queries
{
 
    public  record GetAttemptSubmissionSummaryQuery(Guid AttemptId) : IRequest<RequestResponse<AttemptSubmissionSummaryDto>>;
}
