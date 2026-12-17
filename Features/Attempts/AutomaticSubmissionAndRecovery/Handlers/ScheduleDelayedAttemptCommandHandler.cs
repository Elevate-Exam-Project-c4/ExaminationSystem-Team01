using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class ScheduleDelayedAttemptCommandHandler(DelayedAttemptFinalizerJob job)
    : IRequestHandler<ScheduleDelayedAttemptCommand, Unit>
{
    public Task<Unit> Handle(ScheduleDelayedAttemptCommand request, CancellationToken cancellationToken)
    {
        job.Schedule(request.AttemptId, request.Deadline);
        return Task.FromResult(Unit.Value);
    }
}
