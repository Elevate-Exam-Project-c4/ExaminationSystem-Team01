using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

public sealed record ScheduleDelayedAttemptCommand(Guid AttemptId, DateTime Deadline) : IRequest<Unit>;
