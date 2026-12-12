using exam_system.Common.Constants;
using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using exam_system.Features.Attempts.SubmitAttempt.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [ApiController]
    [Authorize(Roles = AppRoles.Student)]
    [Route("api/attempts")]
    public class SubmitAttemptController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubmitAttemptController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{attemptId:guid}/submit")]
        public async Task<ActionResult<EndPointResponse<SubmitAttemptViewModel>>> Submit([FromRoute] Guid attemptId, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new SubmitAttemptOrchestrator(attemptId), cancellationToken);

            var result = ResultMapper.Map(response, SubmitAttemptViewModel.FromDto, successMessage: "Attempt submitted successfully.");

            return StatusCode(result.StatusCode, result);
        }
    }
}