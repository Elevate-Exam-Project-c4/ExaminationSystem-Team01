using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers;

public sealed class ResumeAttemptOrchestratorHandler
    : IRequestHandler<ResumeAttemptOrchestratorQuery, RequestResponse<ResumeAttemptDto>>
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;

    public ResumeAttemptOrchestratorHandler(
        IMediator mediator,
        ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    public async Task<RequestResponse<ResumeAttemptDto>> Handle(
        ResumeAttemptOrchestratorQuery request,
        CancellationToken cancellationToken)
    {
        var studentResult = CurrentStudentHelper.ResolveStudentId(_currentUserService);
        if (!studentResult.Success)
            return RequestResponse<ResumeAttemptDto>.Fail([.. studentResult.Errors]);

        var finalizedResult = await _mediator.Send(
            new FinalizeAttemptIfExpiredCommand(request.AttemptId),
            cancellationToken);
        if (!finalizedResult.Success)
            return RequestResponse<ResumeAttemptDto>.Fail([.. finalizedResult.Errors]);

        return await _mediator.Send(
            new ResumeAttemptQuery(request.AttemptId, studentResult.Data, finalizedResult.Data),
            cancellationToken);
    }
}
