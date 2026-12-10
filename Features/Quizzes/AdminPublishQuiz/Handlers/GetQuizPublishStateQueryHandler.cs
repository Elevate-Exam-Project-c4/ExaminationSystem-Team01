using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Quizzes.AdminPublishQuiz.Queries;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class GetQuizPublishStateQueryHandler : IRequestHandler<GetQuizPublishStateQuery, RequestResponse<QuizPublishStateDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public GetQuizPublishStateQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizPublishStateDto>> Handle(GetQuizPublishStateQuery request, CancellationToken cancellationToken)
    {
        var quizState = await _quizRepository.GetAllAsNoTracking().IgnoreQueryFilters()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new
            {
                q.Id,
                q.Status,
                q.StartDate,
                q.EndDate,
                q.PublishedAt,
                HasInProgressAttempts = q.Attempts.Any(a => !a.IsDeleted && a.Status == AttemptStatus.InProgress)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (quizState is null)
        {
            return RequestResponse<QuizPublishStateDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        var utcNow = DateTime.UtcNow;
        var availability = QuizAvailabilityHelper.Compute(quizState.Status, quizState.StartDate, quizState.EndDate, quizState.HasInProgressAttempts, utcNow);

        DateTime? publishedAtUtc = quizState.PublishedAt.HasValue
            ? DateTime.SpecifyKind(quizState.PublishedAt.Value, DateTimeKind.Utc)
            : null;

        return RequestResponse<QuizPublishStateDto>.OK(new QuizPublishStateDto(
            QuizId: quizState.Id,
            Status: quizState.Status,
            Availability: availability,
            PublishedAt: publishedAtUtc,
            StartDateUtc: quizState.StartDate,
            EndDateUtc: quizState.EndDate,
            HasInProgressAttempts: quizState.HasInProgressAttempts));
    }
}
