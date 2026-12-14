using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class DeleteAttemptFinalizationScheduleCommandHandler
    : IRequestHandler<DeleteAttemptFinalizationScheduleCommand, RequestResponse<bool>>
{
    private readonly IGenericRepository<AttemptFinalizationSchedule> _scheduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAttemptFinalizationScheduleCommandHandler(
        IGenericRepository<AttemptFinalizationSchedule> scheduleRepository,
        IUnitOfWork unitOfWork)
    {
        _scheduleRepository = scheduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<bool>> Handle(
        DeleteAttemptFinalizationScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await _scheduleRepository.GetAll()
            .FirstOrDefaultAsync(s => s.AttemptId == request.AttemptId, cancellationToken);

        if (schedule is null)
        {
            return RequestResponse<bool>.OK(false);
        }

        _scheduleRepository.Delete(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<bool>.OK(true);
    }
}
