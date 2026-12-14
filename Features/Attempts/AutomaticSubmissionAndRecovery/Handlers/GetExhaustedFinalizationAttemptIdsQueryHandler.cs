using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class GetExhaustedFinalizationAttemptIdsQueryHandler: IRequestHandler<GetExhaustedFinalizationAttemptIdsQuery, RequestResponse<IReadOnlyList<Guid>>>
{
    private readonly IGenericRepository<AttemptFinalizationSchedule> _scheduleRepository;

    public GetExhaustedFinalizationAttemptIdsQueryHandler(
        IGenericRepository<AttemptFinalizationSchedule> scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<RequestResponse<IReadOnlyList<Guid>>> Handle(GetExhaustedFinalizationAttemptIdsQuery request, CancellationToken cancellationToken)
    {
        var maxFailures = request.MaxFailures > 0 ? request.MaxFailures : 1;

        var attemptIds = await _scheduleRepository.GetAllAsNoTracking()
            .Where(s => s.Failures >= maxFailures)
            .Select(s => s.AttemptId)
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<Guid>>.OK(attemptIds);
    }
}