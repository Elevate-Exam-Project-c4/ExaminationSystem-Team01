using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class GetDueScheduledAttemptIdsQueryHandler : IRequestHandler<GetDueScheduledAttemptIdsQuery, RequestResponse<IReadOnlyList<Guid>>>
{
    private readonly IGenericRepository<AttemptFinalizationSchedule> _scheduleRepository;

    public GetDueScheduledAttemptIdsQueryHandler(IGenericRepository<AttemptFinalizationSchedule> scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<RequestResponse<IReadOnlyList<Guid>>> Handle(GetDueScheduledAttemptIdsQuery request, CancellationToken cancellationToken)
    {
        var take = request.Take > 0 ? request.Take : 1;

        var attemptIds = await _scheduleRepository.GetAllAsNoTracking()
            .Where(s => s.DueAt <= request.UtcNow
                        && (s.NextRetryAt == null || s.NextRetryAt <= request.UtcNow))
            .OrderBy(s => s.DueAt)
            .ThenBy(s => s.Id)
            .Select(s => s.AttemptId)
            .Take(take)
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<Guid>>.OK(attemptIds);
    }
}