using exam_system.Features.ReviewAttempt.Queries;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewAttemptController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReviewAttemptController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // Review Attempt
        [HttpGet("{attemptId:guid}")]
        public async Task<IActionResult> ReviewAttempt(
            [FromRoute] Guid attemptId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ReviewAttemptOrchestrator(attemptId),
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Attempt reviewed successfully");

            return StatusCode(response.StatusCode, response);
        }
    }
}
