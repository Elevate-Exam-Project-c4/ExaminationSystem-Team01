using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands
{
    public record FinalizeAttemptsCommand( Guid? AttemptId = null, Guid? QuizId = null,bool SystemExecution = false) : IRequest<RequestResponse<int>>;
}
