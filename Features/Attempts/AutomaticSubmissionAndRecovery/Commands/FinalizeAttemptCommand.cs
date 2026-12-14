using exam_system.Domain.Enums;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

public  record FinalizeAttemptCommand(Guid AttemptId): IRequest<RequestResponse<AttemptSubmissionOutcome>>;