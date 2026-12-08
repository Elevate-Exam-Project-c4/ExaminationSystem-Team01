using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Enroll;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class StartAttemptCommandHandler : IRequestHandler<StartAttemptCommand, RequestResponse<StartAttemptResultDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IGenericRepository<Enrollment> _enrollmentRepository;
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAttemptFinalizationService _finalizationService;
    private readonly IAttemptAutoSubmissionScheduler _autoSubmissionScheduler;

    public StartAttemptCommandHandler(
        IGenericRepository<Quiz> quizRepository,
        IGenericRepository<Enrollment> enrollmentRepository,
        IGenericRepository<QuizAttempt> attemptRepository,
        IGenericRepository<QuizQuestion> quizQuestionRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAttemptFinalizationService finalizationService,
        IAttemptAutoSubmissionScheduler autoSubmissionScheduler)
    {
        _quizRepository = quizRepository;
        _enrollmentRepository = enrollmentRepository;
        _attemptRepository = attemptRepository;
        _quizQuestionRepository = quizQuestionRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _finalizationService = finalizationService;
        _autoSubmissionScheduler = autoSubmissionScheduler;
    }

    public async Task<RequestResponse<StartAttemptResultDto>> Handle(StartAttemptCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(_currentUserService.UserId, out var studentId))
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

        // Resolve any expired attempts first so active-attempt and remaining-tries checks are accurate.
        await _finalizationService.FinalizeExpiredAttemptsForStudentAsync(studentId, cancellationToken);

        var quiz = await _quizRepository.GetAllAsNoTracking()
            .Where(q => q.Id == request.QuizId
                        && q.Status == QuizStatus.Published
                        && !q.Diploma.IsDeleted)
            .Select(q => new
            {
                q.Id,
                q.DiplomaId,
                q.Title,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));

        var isEnrolled = await _enrollmentRepository.GetAllAsNoTracking()
            .AnyAsync(e => e.StudentId == studentId && e.DiplomaId == quiz.DiplomaId, cancellationToken);

        if (!isEnrolled)
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Forbidden("Quiz.NotEnrolled", "You must be enrolled in the diploma to start this quiz."));

        var utcNow = DateTime.UtcNow;

        var activeAttempt = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.StudentId == studentId && a.Status == AttemptStatus.InProgress)
            .Select(a => new { a.Id, a.QuizId, a.Deadline })
            .FirstOrDefaultAsync(cancellationToken);

        if (activeAttempt is not null)
        {
            if (activeAttempt.QuizId == request.QuizId)
            {
                return RequestResponse<StartAttemptResultDto>.OK(
                    new StartAttemptResultDto(activeAttempt.Id, IsNewAttempt: false));
            }

            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Attempt.ActiveAttemptExists", "You already have an active attempt on another quiz."));
        }

        var startUtc = DateTime.SpecifyKind(quiz.StartDate, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(quiz.EndDate, DateTimeKind.Utc);

        if (utcNow < startUtc)
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Quiz.NotStarted", "This quiz is not open yet."));

        if (utcNow >= endUtc)
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Quiz.EntryClosed", "The entry window for this quiz has closed."));

        var finalizedCount = await _attemptRepository.GetAllAsNoTracking()
            .CountAsync(a => a.StudentId == studentId
                             && a.QuizId == request.QuizId
                             && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut),
                cancellationToken);

        if (quiz.MaxAttempts.HasValue && finalizedCount >= quiz.MaxAttempts.Value)
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Quiz.MaxAttemptsReached", "You have reached the maximum number of attempts for this quiz."));

        var quizQuestions = await _quizQuestionRepository.GetAllAsNoTracking()
            .Where(qq => qq.QuizId == quiz.Id)
            .Include(qq => qq.Question)
                .ThenInclude(q => q.QuestionChoices)
                    .ThenInclude(qc => qc.Choice)
            .ToListAsync(cancellationToken);

        if (quizQuestions.Count == 0)
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Quiz.NoQuestions", "This quiz has no questions configured."));

        var maxAttemptNumber = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.StudentId == studentId && a.QuizId == request.QuizId)
            .Select(a => (int?)a.AttemptNumber)
            .MaxAsync(cancellationToken) ?? 0;

        var startTime = DateTime.UtcNow;
        var deadline = startTime.AddMinutes(quiz.DurationMinutes);

        var attempt = new QuizAttempt
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            QuizId = quiz.Id,
            Status = AttemptStatus.InProgress,
            AttemptNumber = maxAttemptNumber + 1,
            StartTime = startTime,
            Deadline = deadline,
            CurrentQuestionIndex = 0,
            NavigationVersion = 1,
            QuizTitleSnapshot = quiz.Title,
            PassScoreSnapshot = quiz.PassScore
        };

        var shuffledQuestions = Shuffle(quizQuestions);
        for (var qIndex = 0; qIndex < shuffledQuestions.Count; qIndex++)
        {
            var qq = shuffledQuestions[qIndex];
            var attemptQuestion = new AttemptQuestion
            {
                Id = Guid.NewGuid(),
                AttemptId = attempt.Id,
                QuestionId = qq.QuestionId,
                Text = qq.Question.Text,
                Explanation = qq.Question.Explanation,
                OrderIndex = qIndex
            };

            var shuffledChoices = Shuffle(qq.Question.QuestionChoices.ToList());
            for (var cIndex = 0; cIndex < shuffledChoices.Count; cIndex++)
            {
                var qc = shuffledChoices[cIndex];
                attemptQuestion.AttemptQuestionChoices.Add(new AttemptQuestionChoice
                {
                    Id = Guid.NewGuid(),
                    AttemptId = attempt.Id,
                    QuestionId = qq.QuestionId,
                    ChoiceId = qc.ChoiceId,
                    Text = qc.Choice.Text,
                    IsCorrect = qc.IsCorrect,
                    OrderIndex = cIndex
                });
            }

            attempt.AttemptQuestions.Add(attemptQuestion);
        }

        _attemptRepository.Add(attempt);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            var concurrentActive = await _attemptRepository.GetAllAsNoTracking()
                .Where(a => a.StudentId == studentId && a.Status == AttemptStatus.InProgress)
                .Select(a => new { a.Id, a.QuizId })
                .FirstOrDefaultAsync(cancellationToken);

            if (concurrentActive is not null && concurrentActive.QuizId == request.QuizId)
            {
                return RequestResponse<StartAttemptResultDto>.OK(
                    new StartAttemptResultDto(concurrentActive.Id, IsNewAttempt: false));
            }

            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Attempt.ActiveAttemptExists", "You already have an active attempt."));
        }

        _autoSubmissionScheduler.ScheduleAutoSubmission(attempt.Id, attempt.Deadline);

        return RequestResponse<StartAttemptResultDto>.OK(
            new StartAttemptResultDto(attempt.Id, IsNewAttempt: true));
    }

    private static List<T> Shuffle<T>(List<T> source)
    {
        var list = new List<T>(source);
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        return list;
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException is SqlException { Number: 2601 or 2627 };
}
