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

    public BrowseQuizzesQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<PaginatedResult<QuizListItemDto>>> Handle(BrowseQuizzesQuery request, CancellationToken cancellationToken)
    {
        var query = _quizRepository.GetAllAsNoTracking().IgnoreQueryFilters().Where(q => !q.IsDeleted && !q.Diploma.IsDeleted && q.DiplomaId == request.DiplomaId);

        var filter = request.Filter;
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(q => q.Title.Contains(term));
        }

        if (filter.Status.HasValue)
            query = query.Where(q => q.Status == filter.Status.Value);

        var pagedRows = await query.OrderByDescending(q => q.CreatedAt).ThenBy(q => q.Id)
            .Select(q => new QuizListItemDto
            (
                q.Id,
                q.DiplomaId,
                q.Title,
                DateTime.SpecifyKind(q.StartDate, DateTimeKind.Utc),
                DateTime.SpecifyKind(q.EndDate, DateTimeKind.Utc),
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts,
                q.Status,
                QuizAvailabilityHelper.Compute(q.Status, q.StartDate, q.EndDate, q.Attempts.Any(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress), DateTime.UtcNow),
                q.PublishedAt.HasValue ? DateTime.SpecifyKind(q.PublishedAt.Value, DateTimeKind.Utc) : null,
                q.QuizQuestions.Count(qq => !qq.IsDeleted),
                q.Attempts.Count(a => !a.IsDeleted),
                q.Attempts.Any(),
                q.CreatedAt
            ))
            .ToPagedResultAsync(filter, cancellationToken);

        return RequestResponse<PaginatedResult<QuizListItemDto>>.OK(new PaginatedResult<QuizListItemDto>
        {
            Items = pagedRows.Items,
            PageNumber = pagedRows.PageNumber,
            PageSize = pagedRows.PageSize,
            TotalCount = pagedRows.TotalCount
        });
    }
}
