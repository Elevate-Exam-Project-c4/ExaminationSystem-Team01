using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Orchestrators
{
    public record GetQuizPerformanceAnalyticsOrchestrator(AnalyticsFilterDto Filter) :IRequest<RequestResponse<QuizPerformanceAnalyticsDto>>;
   
}
