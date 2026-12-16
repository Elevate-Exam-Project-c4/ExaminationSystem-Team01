using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class CreateAttemptFinalizationScheduleCommandHandler
    : IRequestHandler<CreateAttemptFinalizationScheduleCommand, RequestResponse<Guid>>
{
    private readonly IGenericRepository<AttemptFinalizationSchedule> _scheduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAttemptFinalizationScheduleCommandHandler(
        IGenericRepository<AttemptFinalizationSchedule> scheduleRepository,
        IUnitOfWork unitOfWork)
    {
        _scheduleRepository = scheduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<Guid>> Handle(
        CreateAttemptFinalizationScheduleCommand request, CancellationToken cancellationToken)
    {
        var existingScheduleId = await _scheduleRepository.GetAllAsNoTracking()
            .Where(s => s.AttemptId == request.AttemptId)
            .Select(s => (Guid?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingScheduleId.HasValue)
        {
            return RequestResponse<Guid>.OK(existingScheduleId.Value);
        }

        var schedule = new AttemptFinalizationSchedule
        {
            AttemptId = request.AttemptId,
            DueAt = request.DueAt
        };

        _scheduleRepository.Add(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<Guid>.OK(schedule.Id);
    }
}
