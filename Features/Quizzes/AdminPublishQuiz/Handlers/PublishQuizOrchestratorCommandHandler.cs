using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizOrchestratorCommandHandler: IRequestHandler<PublishQuizOrchestratorCommand, RequestResponse<PublishQuizOrchestratorResultDto>>
{
    private readonly IMediator _mediator;

    public PublishQuizOrchestratorCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<PublishQuizOrchestratorResultDto>> Handle(PublishQuizOrchestratorCommand request, CancellationToken cancellationToken)
    {
        var readiness = await _mediator.Send(new GetQuizReadinessQuery(request.QuizId), cancellationToken);

        if (!readiness.Success)
            return RequestResponse<PublishQuizOrchestratorResultDto>.Fail([.. readiness.Errors]);

        if (!readiness.Data.IsReady)
        {
            return RequestResponse<PublishQuizOrchestratorResultDto>.OK(new PublishQuizOrchestratorResultDto(Readiness: readiness.Data));
        }

        var publishResult = await _mediator.Send(new PublishQuizCommand(request.QuizId), cancellationToken);

        if (!publishResult.Success)
            return RequestResponse<PublishQuizOrchestratorResultDto>.Fail([.. publishResult.Errors]);

        return RequestResponse<PublishQuizOrchestratorResultDto>.OK(new PublishQuizOrchestratorResultDto(PublishResult: publishResult.Data));
    }
}
