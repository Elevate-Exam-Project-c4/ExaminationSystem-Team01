using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands
{
    public record FinalizeOverdueAttemptsCommand : IRequest<RequestResponse<FinalizeOverdueAttemptsResultDto>>;
}
