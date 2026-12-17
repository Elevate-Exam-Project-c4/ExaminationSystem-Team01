using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class StartAttemptOrchestratorHandler: IRequestHandler<StartAttemptOrchestratorCommand, RequestResponse<StartAttemptResultDto>>
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public StartAttemptOrchestratorHandler(IMediator mediator, ICurrentUserService currentUserService, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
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
            // Recover only the previously scheduled attempt through the delayed worker.
            // Do not finalize inline or sweep other students as part of Start.
            await _mediator.Send(new ScheduleDelayedAttemptCommand(
                activeAttemptResult.Data.Id, activeAttemptResult.Data.Deadline), CancellationToken.None);
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Attempt.FinalizationPending", "Your previous attempt has expired and is being finalized. Retry shortly."));
        }

        if (activeAttemptResult.Data is not null)
        {
            if (activeAttemptResult.Data.QuizId == request.QuizId)
            {
                // TODO(EXAM-33): Existing unexpired attempt is returned with IsNewAttempt = false
                // so the client continues it via the Resume Attempt endpoint (EXAM-33).
                await _mediator.Send(new ScheduleDelayedAttemptCommand(
                    activeAttemptResult.Data.Id, activeAttemptResult.Data.Deadline), CancellationToken.None);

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
            var createdResult = await _mediator.Send(new CreateQuizAttemptCommand(
                studentId, quiz, questionsResult.Data, startTime), cancellationToken);
            if (!createdResult.Success)
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    // A concurrent Start may have won the unique active-attempt index.
                    // Re-read only after rollback has cleared the failed tracked insert.
                    if (createdResult.Errors.Any(e => e.Code == "Attempt.ActiveAttemptExists"))
                    {
                        var concurrent = await _mediator.Send(new GetActiveStudentAttemptQuery(studentId), cancellationToken);
                        if (concurrent.Success && concurrent.Data is not null
                            && concurrent.Data.QuizId == request.QuizId
                            && DateTime.SpecifyKind(concurrent.Data.Deadline, DateTimeKind.Utc) > DateTime.UtcNow)
                        {
                            await _mediator.Send(new ScheduleDelayedAttemptCommand(
                                concurrent.Data.Id, concurrent.Data.Deadline), CancellationToken.None);
                            return RequestResponse<StartAttemptResultDto>.OK(new StartAttemptResultDto(concurrent.Data.Id, IsNewAttempt: false));
                        }
                    }
                }
                return RequestResponse<StartAttemptResultDto>.Fail([.. createdResult.Errors]);
            }
            var attemptId = createdResult.Data;
            if (ownsTransaction)
                await _unitOfWork.CommitAsync(cancellationToken);

            // Queue only after the attempt and snapshot are committed, at the exact stored deadline.
            // The recurring sweep covers a crash between commit and queueing.
            await _mediator.Send(new ScheduleDelayedAttemptCommand(attemptId, deadline), CancellationToken.None);
            return RequestResponse<StartAttemptResultDto>.OK(new StartAttemptResultDto(attemptId, IsNewAttempt: true));
        }
        catch
        {
            if (ownsTransaction && _unitOfWork.HasActiveTransaction)
                await _unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
