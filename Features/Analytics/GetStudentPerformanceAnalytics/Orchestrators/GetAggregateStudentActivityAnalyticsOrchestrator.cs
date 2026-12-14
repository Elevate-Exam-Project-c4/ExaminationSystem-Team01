using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Orchestrators
{
    public sealed record GetAggregateStudentActivityAnalyticsOrchestrator(AggregateStudentActivityFilterDto Filter): IRequest<RequestResponse<AggregateStudentActivityAnalyticsDto>>;
}
