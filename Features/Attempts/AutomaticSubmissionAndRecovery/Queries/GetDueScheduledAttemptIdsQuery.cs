using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;

public record GetDueScheduledAttemptIdsQuery(DateTime UtcNow, int MaxFailures, int Take)
    : IRequest<RequestResponse<IReadOnlyList<Guid>>>;
