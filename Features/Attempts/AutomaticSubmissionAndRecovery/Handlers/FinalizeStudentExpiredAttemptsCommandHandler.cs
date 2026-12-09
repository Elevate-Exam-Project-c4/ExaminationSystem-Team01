using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class FinalizeStudentExpiredAttemptsCommandHandler : IRequestHandler<FinalizeStudentExpiredAttemptsCommand, RequestResponse>
{
    private readonly IAttemptFinalizationService _finalizationService;

    public FinalizeStudentExpiredAttemptsCommandHandler(IAttemptFinalizationService finalizationService)
    {
        _finalizationService = finalizationService;
    }

    public async Task<RequestResponse> Handle(FinalizeStudentExpiredAttemptsCommand request, CancellationToken cancellationToken)
    {
        await _finalizationService.FinalizeExpiredAttemptsForStudentAsync(request.StudentId, cancellationToken);
        return RequestResponse.OK();
    }
}
