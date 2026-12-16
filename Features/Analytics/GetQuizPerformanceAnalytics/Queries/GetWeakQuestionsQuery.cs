using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries
{
    public record GetWeakQuestionsQuery(AnalyticsFilterDto Filter): IRequest<RequestResponse<List<WeakQuestionDto>>>;
}
