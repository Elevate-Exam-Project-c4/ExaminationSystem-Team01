using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.Shared.Handlers;

public sealed class GetAttemptQuizDurationQueryHandler: IRequestHandler<GetAttemptQuizDurationQuery, RequestResponse<int>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public GetAttemptQuizDurationQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<int>> Handle(GetAttemptQuizDurationQuery request, CancellationToken cancellationToken)
    {
        var durationMinutes = await _quizRepository.GetAllAsNoTracking().IgnoreQueryFilters()
            .Where(q => q.Id == request.QuizId)
            .Select(q => q.DurationMinutes)
            .FirstOrDefaultAsync(cancellationToken);

        return RequestResponse<int>.OK(durationMinutes);
    }
}
