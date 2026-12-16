using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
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

        // Resolve expired attempts before checking active-attempt and remaining-tries eligibility.
        var finalizedResult = await _mediator.Send(new FinalizeOverdueAttemptsOrchestrator(), cancellationToken);
        if (!finalizedResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. finalizedResult.Errors]);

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
            var studentFinalizeResult = await _mediator.Send(new SubmitAttemptCommand(activeAttemptResult.Data.Id, null), cancellationToken);

            if (!studentFinalizeResult.Success)
                return RequestResponse<StartAttemptResultDto>.Fail([.. studentFinalizeResult.Errors]);

            activeAttemptResult = await _mediator.Send(new GetActiveStudentAttemptQuery(studentId), cancellationToken);
        }

        if (activeAttemptResult.Data is not null)
        {
            if (activeAttemptResult.Data.QuizId == request.QuizId)
            {
                // TODO(EXAM-33): Existing unexpired attempt is returned with IsNewAttempt = false
                // so the client continues it via the Resume Attempt endpoint (EXAM-33).
                var scheduleResult = await _mediator.Send(new ScheduleAttemptFinalizationOrchestrator(activeAttemptResult.Data.Id), cancellationToken);
                if (!scheduleResult.Success)
                    return RequestResponse<StartAttemptResultDto>.Fail([.. scheduleResult.Errors]);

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
            var createdResult = await _mediator.Send(new CreateQuizAttemptCommand(studentId, quiz, questionsResult.Data), cancellationToken);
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
                            var retrySchedule = await _mediator.Send(new ScheduleAttemptFinalizationOrchestrator(concurrent.Data.Id), cancellationToken);
                            if (!retrySchedule.Success)
                                return RequestResponse<StartAttemptResultDto>.Fail([.. retrySchedule.Errors]);
                            return RequestResponse<StartAttemptResultDto>.OK(new StartAttemptResultDto(concurrent.Data.Id, IsNewAttempt: false));
                        }
                    }
                }
                return RequestResponse<StartAttemptResultDto>.Fail([.. createdResult.Errors]);
            }
            var attemptId = createdResult.Data;
            var scheduled = await _mediator.Send(new ScheduleAttemptFinalizationOrchestrator(attemptId), cancellationToken);
            if (!scheduled.Success)
            {
                if (ownsTransaction)
                    await _unitOfWork.RollbackAsync(cancellationToken);
                return RequestResponse<StartAttemptResultDto>.Fail([.. scheduled.Errors]);
            }
            if (ownsTransaction)
                await _unitOfWork.CommitAsync(cancellationToken);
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
