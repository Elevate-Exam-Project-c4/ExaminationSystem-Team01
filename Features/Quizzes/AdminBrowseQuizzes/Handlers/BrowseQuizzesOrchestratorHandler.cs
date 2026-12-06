using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Orchestrators;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Handlers;

public sealed class BrowseQuizzesOrchestratorHandler: IRequestHandler<BrowseQuizzesOrchestratorCommand, RequestResponse<PaginatedResult<QuizListItemDto>>>
{
    private readonly IMediator _mediator;
    private readonly IGenericRepository<Diploma> _diplomaRepository;

    public BrowseQuizzesOrchestratorHandler(IMediator mediator, IGenericRepository<Diploma> diplomaRepository)
    {
        _mediator = mediator;
        _diplomaRepository = diplomaRepository;
    }

    public async Task<RequestResponse<PaginatedResult<QuizListItemDto>>> Handle(BrowseQuizzesOrchestratorCommand request, CancellationToken cancellationToken)
    {
        var diplomaExists = await _diplomaRepository.GetAllAsNoTracking().AnyAsync(d => d.Id == request.DiplomaId, cancellationToken);

        if (!diplomaExists)
            return RequestResponse<PaginatedResult<QuizListItemDto>>.Fail(
                Error.NotFound("Diploma.NotFound", $"Diploma with id '{request.DiplomaId}' was not found."));

        return await _mediator.Send(new BrowseQuizzesQuery(request.DiplomaId, request.Filter), cancellationToken);
    }
}
