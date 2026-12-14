using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public class GetAttemptStateQueryHandler : IRequestHandler<GetAttemptStateQuery, RequestResponse<AttemptStateDto>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;

    public GetAttemptStateQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
    {
        _attemptRepository = attemptRepository;
    }

    public async Task<RequestResponse<AttemptStateDto>> Handle( GetAttemptStateQuery request, CancellationToken cancellationToken)
    {
        var attempt = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Id == request.AttemptId)
            .Select(a => new AttemptStateDto(a.Id, a.Status, a.Deadline))
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
        {
            return RequestResponse<AttemptStateDto>.Fail( Error.NotFound("Attempt.NotFound", $"Attempt with id '{request.AttemptId}' was not found."));
        }

        return RequestResponse<AttemptStateDto>.OK(attempt);
    }
}