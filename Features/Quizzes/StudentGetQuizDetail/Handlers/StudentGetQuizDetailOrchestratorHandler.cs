using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Quizzes.StudentGetQuizDetail.DTOs;
using exam_system.Features.Quizzes.StudentGetQuizDetail.Orchestrators;
using exam_system.Features.Quizzes.StudentGetQuizDetail.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.Handlers;

public sealed class StudentGetQuizDetailOrchestratorHandler
    : IRequestHandler<StudentGetQuizDetailOrchestratorQuery, RequestResponse<StudentQuizDetailDto>>
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;

    public StudentGetQuizDetailOrchestratorHandler(
        IMediator mediator,
        ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    public async Task<RequestResponse<StudentQuizDetailDto>> Handle(
        StudentGetQuizDetailOrchestratorQuery request,
        CancellationToken cancellationToken)
    {
        var studentResult = CurrentStudentHelper.ResolveStudentId(_currentUserService);
        if (!studentResult.Success)
            return RequestResponse<StudentQuizDetailDto>.Fail([.. studentResult.Errors]);

        var studentId = studentResult.Data;

        await _mediator.Send(new FinalizeStudentExpiredAttemptsCommand(studentId), cancellationToken);

        var quizDetailResult = await _mediator.Send(
            new StudentGetQuizDetailQuery(request.QuizId, studentId),
            cancellationToken);
        if (!quizDetailResult.Success)
            return RequestResponse<StudentQuizDetailDto>.Fail([.. quizDetailResult.Errors]);

        var enrollmentResult = await _mediator.Send(
            new CheckStudentEnrollmentQuery(studentId, quizDetailResult.Data.DiplomaId),
            cancellationToken);
        if (!enrollmentResult.Success)
            return RequestResponse<StudentQuizDetailDto>.Fail([.. enrollmentResult.Errors]);

        return RequestResponse<StudentQuizDetailDto>.OK(
            quizDetailResult.Data with { IsEnrolled = enrollmentResult.Data });
    }
}
