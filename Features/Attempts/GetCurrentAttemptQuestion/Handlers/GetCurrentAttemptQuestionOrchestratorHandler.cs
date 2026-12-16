using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.Orchestrators;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.Queries;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.Handlers;

public sealed class GetCurrentAttemptQuestionOrchestratorHandler: IRequestHandler<GetCurrentAttemptQuestionOrchestrator, RequestResponse<AttemptQuestionSnapshotDto>>
{
    private readonly IMediator _mediator;

    public GetCurrentAttemptQuestionOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<AttemptQuestionSnapshotDto>> Handle(GetCurrentAttemptQuestionOrchestrator request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(new GetCurrentAttemptQuestionQuery(request.AttemptId), cancellationToken);
    }
}
