using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;

public record GetExhaustedFinalizationAttemptIdsQuery(int MaxFailures): IRequest<RequestResponse<IReadOnlyList<Guid>>>;