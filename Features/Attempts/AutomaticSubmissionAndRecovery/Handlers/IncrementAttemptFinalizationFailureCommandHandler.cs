using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class IncrementAttemptFinalizationFailureCommandHandler
    : IRequestHandler<IncrementAttemptFinalizationFailureCommand, RequestResponse<int>>
{
    private readonly IGenericRepository<AttemptFinalizationSchedule> _scheduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public IncrementAttemptFinalizationFailureCommandHandler(
        IGenericRepository<AttemptFinalizationSchedule> scheduleRepository,
        IUnitOfWork unitOfWork)
    {
        _scheduleRepository = scheduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<int>> Handle(
        IncrementAttemptFinalizationFailureCommand request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var schedule = await _scheduleRepository.GetAll()
            .FirstOrDefaultAsync(s => s.AttemptId == request.AttemptId, cancellationToken);

        if (schedule is null)
        {
            schedule = new AttemptFinalizationSchedule
            {
                AttemptId = request.AttemptId,
                DueAt = request.DueAt,
                Failures = 1,
                LastErrorAt = utcNow
            };

            _scheduleRepository.Add(schedule);
        }
        else
        {
            schedule.Failures++;
            schedule.LastErrorAt = utcNow;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<int>.OK(schedule.Failures);
    }
}
