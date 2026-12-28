using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using Hangfire;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public class StartAttemptOrchestratorHandler : IRequestHandler<StartAttemptOrchestratorCommand, RequestResponse<StartAttemptResultDto>>
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobClient _backgroundJobs;
    private readonly ILogger<StartAttemptOrchestratorHandler> _logger;

    public StartAttemptOrchestratorHandler(IMediator mediator,ICurrentUserService currentUserService,IUnitOfWork unitOfWork,IBackgroundJobClient backgroundJobs, ILogger<StartAttemptOrchestratorHandler> logger)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _backgroundJobs = backgroundJobs;
        _logger = logger;
    }

    public async Task<RequestResponse<StartAttemptResultDto>> Handle(StartAttemptOrchestratorCommand request, CancellationToken cancellationToken)
    {
        if (!AttemptAccessGuard.TryGetStudentId(_currentUserService, out var studentId))
            return RequestResponse<StartAttemptResultDto>.Fail(AttemptAccessGuard.UnauthorizedError());

        var quizResult = await _mediator.Send(new GetPublishedQuizForStartQuery(request.QuizId), cancellationToken);
        if (!quizResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. quizResult.Errors]);

        var quiz = quizResult.Data;

        var enrollmentResult = await _mediator.Send(new CheckStudentEnrollmentQuery(studentId, quiz.DiplomaId), cancellationToken);

        if (!enrollmentResult.Data)
            return RequestResponse<StartAttemptResultDto>.Fail(Error.Forbidden("Quiz.NotEnrolled", "You must be enrolled in the diploma to start this quiz."));

        var activeAttemptResult = await _mediator.Send(new GetActiveStudentAttemptQuery(studentId), cancellationToken);

        if (activeAttemptResult.Data is not null
            && DateTime.SpecifyKind(activeAttemptResult.Data.Deadline, DateTimeKind.Utc) <= DateTime.UtcNow)
        {
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Attempt.FinalizationPending", "Your previous attempt has expired and is being finalized. Retry shortly."));
        }

        if (activeAttemptResult.Data is not null)
        {
            if (activeAttemptResult.Data.QuizId == request.QuizId)
            {
                var existingDeadline = DateTime.SpecifyKind(activeAttemptResult.Data.Deadline, DateTimeKind.Utc);
                TryScheduleFinalization(activeAttemptResult.Data.Id, quiz.Id, studentId, existingDeadline);

                // TODO Resume Attempt endpoint Existing unexpired attempt is returned with IsNewAttempt = false
                return RequestResponse<StartAttemptResultDto>.OK(new StartAttemptResultDto(activeAttemptResult.Data.Id, IsNewAttempt: false));
            }

            return RequestResponse<StartAttemptResultDto>.Fail(Error.Conflict("Attempt.ActiveAttemptExists", "You already have an active attempt on another quiz."));
        }

        var eligibilityResult = await _mediator.Send(new VerifyQuizStartEligibilityQuery(
                studentId, quiz.Id, quiz.StartDate, quiz.EndDate, quiz.MaxAttempts), cancellationToken);

        if (!eligibilityResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. eligibilityResult.Errors]);

        var questionsResult = await _mediator.Send(new GetQuizQuestionsForAttemptQuery(quiz.Id), cancellationToken);
        if (!questionsResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. questionsResult.Errors]);
        var ownsTransaction = !_unitOfWork.HasActiveTransaction;
        if (ownsTransaction)
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var startTime = DateTime.UtcNow;
            var deadline = startTime.AddMinutes(quiz.DurationMinutes);

            var createdResult = await _mediator.Send(new CreateQuizAttemptCommand(studentId, quiz, questionsResult.Data, startTime), cancellationToken);
            if (!createdResult.Success)
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);

                    if (createdResult.Errors.Any(e => e.Code == "Attempt.ActiveAttemptExists"))
                    {
                        var concurrent = await _mediator.Send(new GetActiveStudentAttemptQuery(studentId), cancellationToken);
                        if (concurrent.Success && concurrent.Data is not null
                            && concurrent.Data.QuizId == request.QuizId
                            && DateTime.SpecifyKind(concurrent.Data.Deadline, DateTimeKind.Utc) > DateTime.UtcNow)
                        {
                            TryScheduleFinalization(concurrent.Data.Id, quiz.Id, studentId, DateTime.SpecifyKind(concurrent.Data.Deadline, DateTimeKind.Utc));

                            return RequestResponse<StartAttemptResultDto>.OK(new StartAttemptResultDto(concurrent.Data.Id, IsNewAttempt: false));
                        }
                    }
                }
                return RequestResponse<StartAttemptResultDto>.Fail([.. createdResult.Errors]);
            }

            var attemptId = createdResult.Data;

            if (ownsTransaction)
                await _unitOfWork.CommitAsync(cancellationToken);

            TryScheduleFinalization(attemptId, quiz.Id, studentId, deadline);

            return RequestResponse<StartAttemptResultDto>.OK(new StartAttemptResultDto(attemptId, IsNewAttempt: true));
        }
        catch
        {
            if (ownsTransaction && _unitOfWork.HasActiveTransaction)
                await _unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private void TryScheduleFinalization(Guid attemptId, Guid quizId, Guid studentId, DateTime deadlineUtc)
    {
        try
        {
            _backgroundJobs.Schedule<DelayedAttemptFinalizerJob>(
                job => job.FinalizeAsync(attemptId),
                new DateTimeOffset(deadlineUtc.AddSeconds(1)));
        }
        catch (Exception exception)
        {
            _logger.LogError( exception, "Could not schedule the finalization job for attempt {AttemptId} on quiz {QuizId} for student {StudentId}. The attempt deadline is {DeadlineUtc}. The attempt stays open and the recovery job will finalize it.",
                attemptId,
                quizId,
                studentId,deadlineUtc.ToString("O"));
        }
    }
}
