using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands
{
    public record FinalizeAttemptsCommand(Guid? AttemptId = null) : IRequest<RequestResponse<int>>;
}
