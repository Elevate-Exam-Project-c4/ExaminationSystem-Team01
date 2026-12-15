using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class GetOverdueInProgressAttemptIdsQueryHandler : IRequestHandler<GetOverdueInProgressAttemptIdsQuery, RequestResponse<IReadOnlyList<Guid>>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;

    public GetOverdueInProgressAttemptIdsQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
    {
        _attemptRepository = attemptRepository;
    }

    public async Task<RequestResponse<IReadOnlyList<Guid>>> Handle(
        GetOverdueInProgressAttemptIdsQuery request, CancellationToken cancellationToken)
    {
        var take = request.Take > 0 ? request.Take : 1;
        IReadOnlyCollection<Guid> excluded = request.ExcludeAttemptIds ?? [];

        var attemptIds = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Status == AttemptStatus.InProgress
                        && a.Deadline <= request.UtcNow
                        && a.FinalizationSchedule == null
                        && !excluded.Contains(a.Id))
            .OrderBy(a => a.Deadline)
            .ThenBy(a => a.Id)
            .Select(a => a.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<Guid>>.OK(attemptIds);
    }
}