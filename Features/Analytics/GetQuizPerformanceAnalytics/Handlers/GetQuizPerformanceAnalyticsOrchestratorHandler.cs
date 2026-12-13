using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Orchestrators;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Handlers
{
    public sealed class GetQuizPerformanceAnalyticsOrchestratorHandler
    : IRequestHandler<
        GetQuizPerformanceAnalyticsOrchestrator,
        RequestResponse<QuizPerformanceAnalyticsDto>>
    {
        private readonly IMediator _mediator;
        private readonly IMemoryCache _cache;

        private readonly record struct AnalyticsCacheKey( Guid? DiplomaId,long? FromUtcTicks,long? ToUtcTicks);

        public GetQuizPerformanceAnalyticsOrchestratorHandler(IMediator mediator,IMemoryCache cache)
        {
            _mediator = mediator;
            _cache = cache;
        }

        public async Task<RequestResponse<QuizPerformanceAnalyticsDto>> Handle( GetQuizPerformanceAnalyticsOrchestrator request,CancellationToken cancellationToken)
        {
            // 1. Validate filters.
            if (request.Filter is null)
            {
                return RequestResponse<QuizPerformanceAnalyticsDto>.Fail(
                    Error.Validation(
                        "Analytics.InvalidFilter",
                        "Analytics filter is required."));
            }

            var filter = request.Filter;

            if (filter.DiplomaId.HasValue && filter.DiplomaId.Value == Guid.Empty)
            {
                return RequestResponse<QuizPerformanceAnalyticsDto>.Fail(
                    Error.Validation(
                        "Analytics.InvalidDiplomaId",
                        "DiplomaId must be a valid identifier.",
                        "diplomaId"));
            }

            if (filter.From.HasValue && filter.To.HasValue &&filter.To.Value < filter.From.Value)
            {
                return RequestResponse<QuizPerformanceAnalyticsDto>.Fail(
                    Error.Validation(
                        "Analytics.InvalidDateRange",
                        "To date must not be earlier than From date.",
                        "to"));
            }

            // 2. Normalize dates to UTC.
            var normalizedFilter = filter with
            {
                From = filter.From?.ToUniversalTime(),
                To = filter.To?.ToUniversalTime()
            };

            // 3. Build cache key.
            var cacheKey = new AnalyticsCacheKey(
                normalizedFilter.DiplomaId,
                normalizedFilter.From?.UtcDateTime.Ticks,
                normalizedFilter.To?.UtcDateTime.Ticks);

            // 4. Return cached result.
            if (_cache.TryGetValue( cacheKey, out QuizPerformanceAnalyticsDto? cachedResult) &&cachedResult is not null)
            {
                return RequestResponse<QuizPerformanceAnalyticsDto>.OK(cachedResult);
            }

            // 5. Get quiz pass rates.
            var quizResult = await _mediator.Send( new GetQuizPassRatesQuery(normalizedFilter),cancellationToken);

            if (!quizResult.Success)
            {
                return RequestResponse<QuizPerformanceAnalyticsDto>.Fail(quizResult.Errors.ToArray());
            }

            // 6. Get weak questions.
            var questionResult = await _mediator.Send( new GetWeakQuestionsQuery(normalizedFilter), cancellationToken);

            if (!questionResult.Success)
            {
                return RequestResponse<QuizPerformanceAnalyticsDto>.Fail(questionResult.Errors.ToArray());
            }

            // 7. Combine results.
            var result = new QuizPerformanceAnalyticsDto(
                TotalAttempts: quizResult.Data.Sum(q =>q.TotalAttempts),
                QuizPassRates: quizResult.Data,
                WeakQuestions: questionResult.Data
            );

            // 8. Cache final result for 10 minutes.
            // Empty results are cached as well.
            _cache.Set( cacheKey,result,new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                });

            return RequestResponse<QuizPerformanceAnalyticsDto>.OK(result);
        }
    }
}
