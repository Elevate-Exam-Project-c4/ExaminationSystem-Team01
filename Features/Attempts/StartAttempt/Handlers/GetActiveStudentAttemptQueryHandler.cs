using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class GetActiveStudentAttemptQueryHandler : IRequestHandler<GetActiveStudentAttemptQuery, RequestResponse<ActiveAttemptSummaryDto?>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;

    public GetActiveStudentAttemptQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
    {
        _attemptRepository = attemptRepository;
    }

    public async Task<RequestResponse<ActiveAttemptSummaryDto?>> Handle(GetActiveStudentAttemptQuery request, CancellationToken cancellationToken)
    {
        var activeAttempt = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.StudentId == request.StudentId && a.Status == AttemptStatus.InProgress)
            .Select(a => new ActiveAttemptSummaryDto(a.Id, a.QuizId, a.Deadline))
            .FirstOrDefaultAsync(cancellationToken);

        return RequestResponse<ActiveAttemptSummaryDto?>.OK(activeAttempt);
    }
}
