using exam_system.Common.Constants;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Orchestrators;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModel;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Orchestrators;
using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.ViewModel;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace exam_system.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    [Route("api/admin/analytics")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AnalyticsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("quiz-performance")]
        public async Task<IActionResult> GetQuizPerformance([FromQuery] Guid? diplomaId,[FromQuery] DateTimeOffset? from,[FromQuery] DateTimeOffset? to,CancellationToken cancellationToken)
        {


            var filter = new AnalyticsFilterDto(diplomaId, from,to);

            var result = await _mediator.Send(new GetQuizPerformanceAnalyticsOrchestrator(filter), cancellationToken);

            var response = ResultMapper.Map(
                result,
                dto => new QuizPerformanceAnalyticsViewModel
                {
                    TotalAttempts = dto.TotalAttempts,
                    QuizPassRates = dto.QuizPassRates,
                    WeakQuestions = dto.WeakQuestions
                },
                "Quiz performance analytics retrieved successfully.");

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("aggregate-student-activity")]
        public async Task<IActionResult> GetAggregateStudentActivity(
      [FromQuery] Guid? diplomaId,
      [FromQuery] DateTimeOffset? from,
      [FromQuery] DateTimeOffset? to,
      CancellationToken cancellationToken)
        {
            var filter = new AggregateStudentActivityFilterDto(
                diplomaId,
                from,
                to);

            var result = await _mediator.Send(
                new GetAggregateStudentActivityAnalyticsOrchestrator(filter),
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                dto => new AggregateStudentActivityAnalyticsViewModel
                {
                    AverageScoresByDiploma = dto.AverageScoresByDiploma,
                    DailyAttemptCounts = dto.DailyAttemptCounts
                },
                "Aggregate student activity analytics retrieved successfully.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
