using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Handlers;
public class GetQuizDetailQueryHandler: IRequestHandler<GetQuizDetailQuery, RequestResponse<QuizDetailDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public GetQuizDetailQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizDetailDto>> Handle(GetQuizDetailQuery request,CancellationToken cancellationToken)
    {
        var quizData = await _quizRepository.GetAllAsNoTracking().IgnoreQueryFilters().Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new QuizDetailDto
            (
                q.Id,
                q.DiplomaId,
                q.Diploma.Title,
                q.Title,
                q.Instructions,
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
                q.Attempts.Any(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress),
                q.Attempts.Any(),
                DateTime.SpecifyKind(q.CreatedAt, DateTimeKind.Utc),
                DateTime.SpecifyKind(q.UpdatedAt, DateTimeKind.Utc)
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (quizData is null)
            return RequestResponse<QuizDetailDto>.Fail(Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));

        return RequestResponse<QuizDetailDto>.OK(quizData);
    }
}
