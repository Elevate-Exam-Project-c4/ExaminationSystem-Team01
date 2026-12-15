using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptResults.Handlers
{
    public class CountUnfinalizedAttemptsQueryHandler : IRequestHandler<CountUnfinalizedAttemptsQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;

        public CountUnfinalizedAttemptsQueryHandler(IGenericRepository<QuizAttempt> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<int>> Handle(CountUnfinalizedAttemptsQuery request, CancellationToken cancellationToken)
        {
            var pending = await _repository.GetAllAsNoTracking()
                .CountAsync(a => a.QuizId == request.QuizId && a.Status == AttemptStatus.InProgress, cancellationToken);

            return RequestResponse<int>.OK(pending);
        }
    }
}
