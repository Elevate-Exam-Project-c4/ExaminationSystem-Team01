using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Handlers;

public sealed class BrowseQuizzesQueryHandler: IRequestHandler<BrowseQuizzesQuery, RequestResponse<PaginatedResult<QuizListItemDto>>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public BrowseQuizzesQueryHandler(IGenericRepository<Diploma> diplomaRepository, IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<PaginatedResult<QuizListItemDto>>> Handle(BrowseQuizzesQuery request, CancellationToken cancellationToken)
    {
        var query = _quizRepository.GetAllAsNoTracking().Where(q => q.DiplomaId == request.DiplomaId);
        if(query is null)
            return RequestResponse<PaginatedResult<QuizListItemDto>>.Fail(
                Error.NotFound("Diploma.NotHaveQuizzes", $"Diploma with id '{request.DiplomaId}' does not have any quizzes."));

        var filter = request.Filter;
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(q => q.Title.Contains(term));
        }

        if (filter.Status.HasValue)
            query = query.Where(q => q.Status == filter.Status.Value);

        PaginatedResult<QuizListItemDto> paginatedResult = await query.OrderByDescending(q => q.CreatedAt).ThenBy(q => q.Id)
            .Select(q => new QuizListItemDto(
                q.Id,
                q.DiplomaId,
                q.Title,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts,
                q.Status,
                QuizAvailabilityHelper.Compute(q.Status, q.StartDate, q.EndDate, q.Attempts.Any(a => a.Status == AttemptStatus.InProgress), DateTime.UtcNow),
                q.PublishedAt,
                q.QuizQuestions.Count(),
                q.Attempts.Count(),
                q.Attempts.Count() > 0,
                q.CreatedAt))
            .ToPagedResultAsync(filter, cancellationToken);

        return RequestResponse<PaginatedResult<QuizListItemDto>>.OK(new PaginatedResult<QuizListItemDto>
        {
            Items = paginatedResult.Items,
            PageNumber = paginatedResult.PageNumber,
            PageSize = paginatedResult.PageSize,
            TotalCount = paginatedResult.TotalCount
        });
    }
}
