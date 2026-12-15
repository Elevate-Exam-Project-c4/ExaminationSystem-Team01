using exam_system.Features.Attempts.GetAttemptResults.Orchestrators;
using exam_system.Features.Attempts.GetAttemptResults.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.GetAttemptResults.Controllers
{
    [ApiController]
    [Route("api/attempts/{attemptId:guid}/result")]
    [Authorize(Roles = "Student")]
    public class ViewAttemptResultController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ViewAttemptResultController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<ActionResult<EndPointResponse<AttemptResultViewModel>>> Get(
        Guid attemptId, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new GetAttemptResultOrchestrator(attemptId), cancellationToken);

            var result = ResultMapper.Map(
                response,
                AttemptResultViewModel.FromDto,
                successMessage: "Attempt result retrieved successfully.");

            return StatusCode(result.StatusCode, result);
        }
    }
}
