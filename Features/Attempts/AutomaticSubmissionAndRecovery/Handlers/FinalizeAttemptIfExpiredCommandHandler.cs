using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class FinalizeAttemptIfExpiredCommandHandler : IRequestHandler<FinalizeAttemptIfExpiredCommand, RequestResponse<bool>>
{
    private readonly IAttemptFinalizationService _finalizationService;

    public FinalizeAttemptIfExpiredCommandHandler(IAttemptFinalizationService finalizationService)
    {
        _finalizationService = finalizationService;
    }

    public async Task<RequestResponse<bool>> Handle(FinalizeAttemptIfExpiredCommand request, CancellationToken cancellationToken)
    {
        var finalized = await _finalizationService.FinalizeExpiredAttemptAsync(request.AttemptId, cancellationToken);
        return RequestResponse<bool>.OK(finalized);
    }
}
