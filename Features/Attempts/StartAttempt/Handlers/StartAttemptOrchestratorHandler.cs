using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class StartAttemptOrchestratorHandler
    : IRequestHandler<StartAttemptOrchestratorCommand, RequestResponse<StartAttemptResultDto>>
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;

    public StartAttemptOrchestratorHandler(
        IMediator mediator,
        ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    public async Task<RequestResponse<StartAttemptResultDto>> Handle(
        StartAttemptOrchestratorCommand request,
        CancellationToken cancellationToken)
    {
        var studentResult = CurrentStudentHelper.ResolveStudentId(_currentUserService);
        if (!studentResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. studentResult.Errors]);

        var studentId = studentResult.Data;

        // TODO(EXAM-21): Call the shared finalization action to resolve any expired attempts for this
        // student before checking active-attempt and remaining-tries eligibility.

        var quizResult = await _mediator.Send(new GetPublishedQuizForStartQuery(request.QuizId), cancellationToken);
        if (!quizResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. quizResult.Errors]);

        var quiz = quizResult.Data;

        var enrollmentResult = await _mediator.Send(
            new CheckStudentEnrollmentQuery(studentId, quiz.DiplomaId),
            cancellationToken);
        if (!enrollmentResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. enrollmentResult.Errors]);

        if (!enrollmentResult.Data)
        {
            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Forbidden("Quiz.NotEnrolled", "You must be enrolled in the diploma to start this quiz."));
        }

        var activeAttemptResult = await _mediator.Send(new GetActiveStudentAttemptQuery(studentId), cancellationToken);
        if (!activeAttemptResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. activeAttemptResult.Errors]);

        if (activeAttemptResult.Data is not null)
        {
            if (activeAttemptResult.Data.QuizId == request.QuizId)
            {
                // TODO(EXAM-33): Existing unexpired attempt is returned with IsNewAttempt = false
                // so the client continues it via the Resume Attempt endpoint (EXAM-33).
                return RequestResponse<StartAttemptResultDto>.OK(
                    new StartAttemptResultDto(activeAttemptResult.Data.Id, IsNewAttempt: false));
            }

            return RequestResponse<StartAttemptResultDto>.Fail(
                Error.Conflict("Attempt.ActiveAttemptExists", "You already have an active attempt on another quiz."));
        }

        var eligibilityResult = await _mediator.Send(
            new VerifyQuizStartEligibilityQuery(
                studentId,
                quiz.Id,
                quiz.StartDate,
                quiz.EndDate,
                quiz.MaxAttempts),
            cancellationToken);
        if (!eligibilityResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. eligibilityResult.Errors]);

        var questionsResult = await _mediator.Send(new GetQuizQuestionsForAttemptQuery(quiz.Id), cancellationToken);
        if (!questionsResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. questionsResult.Errors]);

        var createdResult = await _mediator.Send(
            new CreateQuizAttemptCommand(studentId, quiz, questionsResult.Data),
            cancellationToken);
        if (!createdResult.Success)
            return RequestResponse<StartAttemptResultDto>.Fail([.. createdResult.Errors]);

        var created = createdResult.Data;
        if (created.IsNewAttempt)
        {
            // TODO(EXAM-21): Arrange one automatic submission for created.AttemptId at created.DeadlineUtc.
        }

        return RequestResponse<StartAttemptResultDto>.OK(
            new StartAttemptResultDto(created.AttemptId, created.IsNewAttempt));
    }
}
