using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

public record CreateAttemptFinalizationScheduleCommand(Guid AttemptId, DateTime DueAt) : IRequest<RequestResponse<Guid>>;
