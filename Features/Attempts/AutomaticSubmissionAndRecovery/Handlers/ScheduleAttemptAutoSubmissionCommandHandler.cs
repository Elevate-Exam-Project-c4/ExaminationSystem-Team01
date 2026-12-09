using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class ScheduleAttemptAutoSubmissionCommandHandler : IRequestHandler<ScheduleAttemptAutoSubmissionCommand, RequestResponse>
{
    private readonly IAttemptAutoSubmissionScheduler _autoSubmissionScheduler;

    public ScheduleAttemptAutoSubmissionCommandHandler(IAttemptAutoSubmissionScheduler autoSubmissionScheduler)
    {
        _autoSubmissionScheduler = autoSubmissionScheduler;
    }

    public Task<RequestResponse> Handle(ScheduleAttemptAutoSubmissionCommand request, CancellationToken cancellationToken)
    {
        _autoSubmissionScheduler.ScheduleAutoSubmission(request.AttemptId, request.DeadlineUtc);
        return Task.FromResult(RequestResponse.OK());
    }
}
