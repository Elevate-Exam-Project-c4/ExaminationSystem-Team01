using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Handlers
{
    public class GetQuizPassRatesQueryHandler : IRequestHandler<GetQuizPassRatesQuery, RequestResponse<List<QuizPassRateDto>>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public GetQuizPassRatesQueryHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<List<QuizPassRateDto>>> Handle(GetQuizPassRatesQuery request, CancellationToken cancellationToken)
        {
            var rows = await _attemptRepository.GetAllAsNoTracking().ApplyAnalyticsFilters(request.Filter)
                .GroupBy(a => a.QuizId)
                .Select(g => new
                {
                    QuizId = g.Key,
                    //most recent attempt title snapshot
                    QuizTitle = g.OrderByDescending(a => a.Status == AttemptStatus.TimedOut ? a.Deadline : a.SubmittedAt!.Value)
                        .Select(a => a.QuizTitleSnapshot)
                        .FirstOrDefault(),

                    TotalAttempts = g.Count(),

                    PassedAttempts = g.Count(a =>
                        a.Passed == true)
                }).ToListAsync(cancellationToken);

            var result = rows.Select(q => new QuizPassRateDto(
                    q.QuizId,
                    q.QuizTitle,
                    q.TotalAttempts,
                    q.PassedAttempts,
                    Math.Round(q.PassedAttempts * 100m / q.TotalAttempts,2))).OrderBy(q => q.PassRate).ToList();

            return RequestResponse<List<QuizPassRateDto>>.OK(result);
        }
    }
}
