using exam_system.Features.Attempts.GetAttemptHistory.Orchestrators;
using exam_system.Features.Attempts.GetAttemptHistory.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.GetAttemptHistory.Controllers
{
    [ApiController]
    [Route("api/students/me/attemtps")]
    [Authorize(Roles = "Student")]
    public class ViewAttemptHistoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ViewAttemptHistoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<ActionResult<EndPointResponse<PaginatedResult<AttemptHistoryItemViewModel>>>> Get(
            [FromQuery] PaginationRequest pagination, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new GetAttemptHistoryOrchestrator(pagination), cancellationToken);

            var result = ResultMapper.Map(
                response,
                AttemptHistoryItemViewModel.FromPage,
                successMessage: "Attempt history retrieved successfully.");

            return StatusCode(result.StatusCode, result);
        }
    }
}
