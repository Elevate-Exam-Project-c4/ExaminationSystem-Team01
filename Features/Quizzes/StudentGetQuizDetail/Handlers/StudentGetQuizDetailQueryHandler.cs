using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Quizzes.StudentGetQuizDetail.DTOs;
using exam_system.Features.Quizzes.StudentGetQuizDetail.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.Handlers;

public sealed class StudentGetQuizDetailQueryHandler : IRequestHandler<StudentGetQuizDetailQuery, RequestResponse<StudentQuizDetailDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public StudentGetQuizDetailQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<StudentQuizDetailDto>> Handle(StudentGetQuizDetailQuery request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var quizData = await _quizRepository.GetAllAsNoTracking()
            .Where(q => q.Id == request.QuizId
                        && q.Status == QuizStatus.Published
                        && !q.Diploma.IsDeleted)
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
                QuestionCount = q.QuizQuestions.Count(),
                q.PassScore,
                q.MaxAttempts,
                q.Status,
                FinalizedAttemptsCount = q.Attempts.Count(a =>
                    a.StudentId == request.StudentId
                    && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut)),
                ActiveAttemptId = q.Attempts
                    .Where(a => a.StudentId == request.StudentId
                                && a.Status == AttemptStatus.InProgress
                                && a.Deadline > utcNow)
                    .Select(a => (Guid?)a.Id)
                    .FirstOrDefault(),
                HasAnyInProgressAttempts = q.Attempts.Any(a => a.Status == AttemptStatus.InProgress)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (quizData is null)
        {
            return RequestResponse<StudentQuizDetailDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        int? remainingAttempts = quizData.MaxAttempts.HasValue
            ? Math.Max(0, quizData.MaxAttempts.Value - quizData.FinalizedAttemptsCount)
            : null;

        var startUtc = DateTime.SpecifyKind(quizData.StartDate, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(quizData.EndDate, DateTimeKind.Utc);

        var dto = new StudentQuizDetailDto(
            Id: quizData.Id,
            DiplomaId: quizData.DiplomaId,
            DiplomaTitle: quizData.DiplomaTitle,
            Title: quizData.Title,
            Instructions: quizData.Instructions,
            StartDate: startUtc,
            EndDate: endUtc,
            DurationMinutes: quizData.DurationMinutes,
            QuestionCount: quizData.QuestionCount,
            PassScore: quizData.PassScore,
            MaxAttempts: quizData.MaxAttempts,
            RemainingAttempts: remainingAttempts,
            IsEnrolled: false,
            ActiveAttemptId: quizData.ActiveAttemptId,
            Availability: QuizAvailabilityHelper.Compute(
                quizData.Status,
                startUtc,
                endUtc,
                quizData.HasAnyInProgressAttempts,
                utcNow),
            ServerTimeUtc: utcNow);

        return RequestResponse<StudentQuizDetailDto>.OK(dto);
    }
}
