using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

public sealed record ScheduleAttemptAutoSubmissionCommand(Guid AttemptId, DateTime DeadlineUtc) : IRequest<RequestResponse>;
