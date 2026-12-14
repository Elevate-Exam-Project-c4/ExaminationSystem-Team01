using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;

public record GetOverdueInProgressAttemptIdsQuery(DateTime UtcNow, int Take)
    : IRequest<RequestResponse<IReadOnlyList<Guid>>>;
