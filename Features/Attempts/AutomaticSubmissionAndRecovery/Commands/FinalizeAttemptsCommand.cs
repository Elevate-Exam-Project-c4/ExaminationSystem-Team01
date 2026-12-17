using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

// Internal request only: an absent AttemptId selects the system-wide overdue sweep.
// The authenticated submit endpoint must always supply a nonempty AttemptId and StudentId.
public sealed record FinalizeAttemptsCommand(Guid? AttemptId = null, Guid? ActingStudentId = null)
    : IRequest<RequestResponse<int>>;
