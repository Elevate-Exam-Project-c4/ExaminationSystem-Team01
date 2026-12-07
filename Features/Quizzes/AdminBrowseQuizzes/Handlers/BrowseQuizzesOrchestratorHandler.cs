using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Orchestrators;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using exam_system.Features.Quizzes.AdminCreateQuiz.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Handlers;

public sealed class BrowseQuizzesOrchestratorHandler: IRequestHandler<BrowseQuizzesOrchestratorCommand, RequestResponse<PaginatedResult<QuizListItemDto>>>
{
    private readonly IMediator _mediator;

    public BrowseQuizzesOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<PaginatedResult<QuizListItemDto>>> Handle(BrowseQuizzesOrchestratorCommand request, CancellationToken cancellationToken)
    {
        var diplomaCheck = await _mediator.Send(new VerifyDiplomaExistsQuery(request.DiplomaId), cancellationToken);
        if (!diplomaCheck.Success)
            return RequestResponse<PaginatedResult<QuizListItemDto>>.Fail(diplomaCheck.Errors.ToArray());

        return await _mediator.Send(new BrowseQuizzesQuery(request.DiplomaId, request.Filter), cancellationToken);
    }
}
