using exam_system.Common.Constants;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Orchestrators;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModel;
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

            var response = ResultMapper.Map<QuizPerformanceAnalyticsDto,QuizPerformanceAnalyticsViewModel>(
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

      
    }
}
