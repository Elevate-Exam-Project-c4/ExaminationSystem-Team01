using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Orchestrators;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Handlers
{
    public sealed class GetAggregateStudentActivityAnalyticsOrchestratorHandler: IRequestHandler<GetAggregateStudentActivityAnalyticsOrchestrator,RequestResponse<AggregateStudentActivityAnalyticsDto>>
    {
        private readonly IMediator _mediator;
        private readonly IMemoryCache _cache;

        private readonly record struct AnalyticsCacheKey(
            Guid? DiplomaId,
            long? FromUtcTicks,
            long? ToUtcTicks);

        public GetAggregateStudentActivityAnalyticsOrchestratorHandler(IMediator mediator,IMemoryCache cache)
        {
            _mediator = mediator;
            _cache = cache;
        }

        public async Task<RequestResponse<AggregateStudentActivityAnalyticsDto>> Handle(GetAggregateStudentActivityAnalyticsOrchestrator request,CancellationToken cancellationToken)
        {
            var filter = request.Filter;

            if (filter is null)
            {
                return RequestResponse<AggregateStudentActivityAnalyticsDto>.Fail(
                    Error.Validation(
                        "Analytics.InvalidFilter",
                        "Analytics filter is required."));
            }

            if (filter.DiplomaId == Guid.Empty)
            {
                return RequestResponse<AggregateStudentActivityAnalyticsDto>.Fail(
                    Error.Validation(
                        "Analytics.InvalidDiplomaId",
                        "DiplomaId must be a valid identifier.",
                        "diplomaId"));
            }

            if (filter.From.HasValue && filter.To.HasValue && filter.To.Value < filter.From.Value)
            {
                return RequestResponse<AggregateStudentActivityAnalyticsDto>.Fail(
                    Error.Validation(
                        "Analytics.InvalidDateRange",
                        "To date must be greater than or equal to From date.",
                        "to"));
            }

            //Normalize dates to UTC for filtering and caching.
            var fromUtc = filter.From?.UtcDateTime;
            var toUtc = filter.To?.UtcDateTime;

            
            var cacheKey = new AnalyticsCacheKey(
                filter.DiplomaId,
                fromUtc?.Ticks,
                toUtc?.Ticks);

           
            if (_cache.TryGetValue( cacheKey,out AggregateStudentActivityAnalyticsDto? cachedResult) && cachedResult is not null)
            {
                return RequestResponse<AggregateStudentActivityAnalyticsDto>.OK(cachedResult);
            }

          
            var scoresResult = await _mediator.Send(new GetDiplomaAverageScoresQuery(filter),cancellationToken);

            if (!scoresResult.Success)
            {
                return RequestResponse<AggregateStudentActivityAnalyticsDto>.Fail(scoresResult.Errors.ToArray());
            }

            var activityResult = await _mediator.Send(new GetDailyAttemptCountsQuery(filter),cancellationToken);

            if (!activityResult.Success)
            {
                return RequestResponse<AggregateStudentActivityAnalyticsDto>.Fail(activityResult.Errors.ToArray());
            }

           
            var dailyCounts = BuildDailyCounts(
                activityResult.Data,
                fromUtc,
                toUtc);

            var result = new AggregateStudentActivityAnalyticsDto(AverageScoresByDiploma: scoresResult.Data,DailyAttemptCounts: dailyCounts);

            _cache.Set(cacheKey,result,new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(10)
                });

            return RequestResponse<AggregateStudentActivityAnalyticsDto> .OK(result);
        }

        private static IReadOnlyList<DailyAttemptCountDto> BuildDailyCounts(
            List<DailyAttemptCountDto> actualCounts,
            DateTime? fromUtc,
            DateTime? toUtc)
        {
            // Without both boundaries, return dates that have actual activity.
            if (!fromUtc.HasValue || !toUtc.HasValue)
            {
                return actualCounts
                    .OrderBy(x => x.Date)
                    .ToArray();
            }

            var countsByDate = actualCounts.ToDictionary(
                x => x.Date.Date.Ticks,
                x => x.AttemptCount);

            var result = new List<DailyAttemptCountDto>();

            for (var date = fromUtc.Value.Date;
                 date <= toUtc.Value.Date;
                 date = date.AddDays(1))
            {
                countsByDate.TryGetValue(
                    date.Ticks,
                    out var count);

                result.Add(new DailyAttemptCountDto(
                    DateTime.SpecifyKind(
                        date,
                        DateTimeKind.Utc),
                    count));
            }

            return result;
        }
    }
}
