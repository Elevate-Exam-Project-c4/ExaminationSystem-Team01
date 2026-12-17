using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;

// Used by unpublish to reconcile only the affected quiz, never the entire system.
public sealed record FinalizeExpiredQuizAttemptsCommand(Guid QuizId) : IRequest<RequestResponse<int>>;
