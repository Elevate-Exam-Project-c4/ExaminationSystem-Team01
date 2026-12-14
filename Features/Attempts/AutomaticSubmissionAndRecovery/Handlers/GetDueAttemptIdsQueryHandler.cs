using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public  class GetDueAttemptIdsQueryHandler: IRequestHandler<GetDueAttemptIdsQuery, IReadOnlyList<Guid>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;

    public GetDueAttemptIdsQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
    {
        _attemptRepository = attemptRepository;
    }

    public async Task<IReadOnlyList<Guid>> Handle( GetDueAttemptIdsQuery request, CancellationToken cancellationToken)
    {
        var batchSize = request.BatchSize > 0 ? request.BatchSize : 1;

        return await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Status == AttemptStatus.InProgress && a.Deadline <= request.UtcNow)
            .OrderBy(a => a.Deadline)
            .Select(a => a.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }
}