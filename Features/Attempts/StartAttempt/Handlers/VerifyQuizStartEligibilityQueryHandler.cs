using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class VerifyQuizStartEligibilityQueryHandler : IRequestHandler<VerifyQuizStartEligibilityQuery, RequestResponse>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;

    public VerifyQuizStartEligibilityQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
    {
        _attemptRepository = attemptRepository;
    }

    public async Task<RequestResponse> Handle(VerifyQuizStartEligibilityQuery request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;
        var startUtc = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc);

        if (utcNow < startUtc)
        {
            return RequestResponse.Fail(
                Error.Conflict("Quiz.NotStarted", "This quiz is not open yet."));
        }

        if (utcNow >= endUtc)
        {
            return RequestResponse.Fail(
                Error.Conflict("Quiz.EntryClosed", "The entry window for this quiz has closed."));
        }

        if (request.MaxAttempts.HasValue)
        {
            var finalizedCount = await _attemptRepository.GetAllAsNoTracking()
                .CountAsync(a => a.StudentId == request.StudentId
                                 && a.QuizId == request.QuizId
                                 && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut),
                    cancellationToken);

            if (finalizedCount >= request.MaxAttempts.Value)
            {
                return RequestResponse.Fail(
                    Error.Conflict("Quiz.MaxAttemptsReached", "You have reached the maximum number of attempts for this quiz."));
            }
        }

        return RequestResponse.OK();
    }
}
