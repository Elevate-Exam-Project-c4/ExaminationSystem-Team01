using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
public record GetDueAttemptIdsQuery(DateTime UtcNow, int BatchSize): IRequest<IReadOnlyList<Guid>>;