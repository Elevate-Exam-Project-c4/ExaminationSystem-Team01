using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries
{
    public record GetDiplomaAverageScoresQuery(AggregateStudentActivityFilterDto Filter): IRequest<RequestResponse<List<DiplomaAverageScoreDto>>>;
}
