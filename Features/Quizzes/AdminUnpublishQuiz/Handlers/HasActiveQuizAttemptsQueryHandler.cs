using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class HasActiveQuizAttemptsQueryHandler : IRequestHandler<HasActiveQuizAttemptsQuery, RequestResponse<bool>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;

    public HasActiveQuizAttemptsQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
    {
        _attemptRepository = attemptRepository;
    }

    public async Task<RequestResponse<bool>> Handle(HasActiveQuizAttemptsQuery request, CancellationToken cancellationToken)
    {
        var hasActiveAttempts = await _attemptRepository.GetAllAsNoTracking()
            .AnyAsync(a => a.QuizId == request.QuizId && a.Status == AttemptStatus.InProgress, cancellationToken);

        return RequestResponse<bool>.OK(hasActiveAttempts);
    }
}
