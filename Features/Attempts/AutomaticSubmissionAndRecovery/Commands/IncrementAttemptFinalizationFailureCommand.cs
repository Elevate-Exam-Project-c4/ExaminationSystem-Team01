using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

public record IncrementAttemptFinalizationFailureCommand( Guid AttemptId, DateTime DueAt, int MaxRetryBackoffMinutes): IRequest<RequestResponse<int>>;