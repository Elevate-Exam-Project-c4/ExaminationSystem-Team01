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
        var quizData = await _quizRepository.GetAllAsNoTracking().Where(q => q.Id == request.QuizId && !q.Diploma.IsDeleted)
            .Select(q => new
            {
                q.Id,
                q.DiplomaId,
                DiplomaTitle = q.Diploma.Title,
                q.Title,
                q.Instructions,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts,
                q.Status,
                q.PublishedAt,
                QuestionCount = q.QuizQuestions.Count(),
                AttemptCount = q.Attempts.Count(),
                HasInProgressAttempts = q.Attempts.Any(a => a.Status == AttemptStatus.InProgress),
                q.CreatedAt,
                q.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (quizData is null)
            return RequestResponse<QuizDetailDto>.Fail(Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));

        var startUtc = DateTime.SpecifyKind(quizData.StartDate, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(quizData.EndDate, DateTimeKind.Utc);
        var availability = QuizAvailabilityHelper.Compute(quizData.Status, startUtc, endUtc, quizData.HasInProgressAttempts, DateTime.UtcNow);

        QuizDetailDto dto = new(
            Id: quizData.Id,
            DiplomaId: quizData.DiplomaId,
            DiplomaTitle: quizData.DiplomaTitle,
            Title: quizData.Title,
            Instructions: quizData.Instructions,
            StartDate: startUtc,
            EndDate: endUtc,
            DurationMinutes: quizData.DurationMinutes,
            PassScore: quizData.PassScore,
            MaxAttempts: quizData.MaxAttempts,
            Status: quizData.Status,
            Availability: availability,
            PublishedAt: quizData.PublishedAt.HasValue ? DateTime.SpecifyKind(quizData.PublishedAt.Value, DateTimeKind.Utc) : null,
            QuestionCount: quizData.QuestionCount,
            AttemptCount: quizData.AttemptCount,
            HasInProgressAttempts: quizData.HasInProgressAttempts,
            IsSettingsLocked: quizData.AttemptCount > 0,
            CreatedAt: DateTime.SpecifyKind(quizData.CreatedAt, DateTimeKind.Utc),
            UpdatedAt: DateTime.SpecifyKind(quizData.UpdatedAt, DateTimeKind.Utc));

        return RequestResponse<QuizDetailDto>.OK(dto);
    }
}
