using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

public sealed record FinalizeAttemptIfExpiredCommand(Guid AttemptId) : IRequest<RequestResponse<bool>>;
