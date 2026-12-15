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
        var snapshotResult = await _mediator.Send(new GetCurrentAttemptQuestionQuery(request.AttemptId), cancellationToken);

        if (!snapshotResult.Success)
            return snapshotResult;

        var snapshot = snapshotResult.Data;
        var durationResult = await _mediator.Send(new GetAttemptQuizDurationQuery(snapshot.QuizId), cancellationToken);

        if (!durationResult.Success)
            return RequestResponse<AttemptQuestionSnapshotDto>.Fail([.. durationResult.Errors]);

        return RequestResponse<AttemptQuestionSnapshotDto>.OK(snapshot with { DurationMinutes = durationResult.Data });
    }
}
