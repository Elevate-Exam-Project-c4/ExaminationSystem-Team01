using exam_system.Common.Constants;
using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.ResumeAttempt.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Student)]
[Route("api/attempts/{attemptId:guid}")]
public sealed class ResumeAttemptController : ControllerBase
{
    private readonly IMediator _mediator;

    public ResumeAttemptController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("resume")]
    public async Task<ActionResult<EndPointResponse<ResumeAttemptViewModel>>> ResumeAttempt(
        [FromRoute] Guid attemptId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ResumeAttemptOrchestratorQuery(attemptId), cancellationToken);
        var response = ResultMapper.Map(
            result,
            ResumeAttemptViewModel.FromDto,
            successMessage: "Attempt resumed successfully.",
            successStatusCode: StatusCodes.Status200OK);

        return StatusCode(response.StatusCode, response);
    }
}
