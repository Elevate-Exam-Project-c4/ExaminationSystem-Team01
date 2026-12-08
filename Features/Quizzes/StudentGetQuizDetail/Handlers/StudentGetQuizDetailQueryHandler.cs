using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Enroll;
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
    private readonly IGenericRepository<Enrollment> _enrollmentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAttemptFinalizationService _finalizationService;

    public StudentGetQuizDetailQueryHandler(
        IGenericRepository<Quiz> quizRepository,
        IGenericRepository<Enrollment> enrollmentRepository,
        ICurrentUserService currentUserService,
        IAttemptFinalizationService finalizationService)
    {
        _quizRepository = quizRepository;
        _enrollmentRepository = enrollmentRepository;
        _currentUserService = currentUserService;
        _finalizationService = finalizationService;
    }

    public async Task<RequestResponse<StudentQuizDetailDto>> Handle(StudentGetQuizDetailQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(_currentUserService.UserId, out var studentId))
            return RequestResponse<StudentQuizDetailDto>.Fail(
                Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

        await _finalizationService.FinalizeExpiredAttemptsForStudentAsync(studentId, cancellationToken);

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
                    a.StudentId == studentId
                    && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut)),
                ActiveAttemptId = q.Attempts
                    .Where(a => a.StudentId == studentId
                                && a.Status == AttemptStatus.InProgress
                                && a.Deadline > utcNow)
                    .Select(a => (Guid?)a.Id)
                    .FirstOrDefault(),
                HasAnyInProgressAttempts = q.Attempts.Any(a => a.Status == AttemptStatus.InProgress)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (quizData is null)
            return RequestResponse<StudentQuizDetailDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));

        var isEnrolled = await _enrollmentRepository.GetAllAsNoTracking()
            .AnyAsync(e => e.StudentId == studentId && e.DiplomaId == quizData.DiplomaId, cancellationToken);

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
            IsEnrolled: isEnrolled,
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
