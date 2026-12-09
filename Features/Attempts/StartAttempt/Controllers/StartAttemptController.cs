using exam_system.Common.Constants;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.StartAttempt.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Student)]
[Route("api/quizzes/{quizId:guid}/attempts")]
public sealed class StartAttemptController : ControllerBase
{
    private readonly IMediator _mediator;

    public StartAttemptController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("start")]
    public async Task<ActionResult<EndPointResponse<StartAttemptResponseViewModel>>> StartAttempt(
        [FromRoute] Guid quizId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new StartAttemptOrchestratorCommand(quizId), cancellationToken);

        if (!result.Success)
        {
            var failure = ResultMapper.Map(result, StartAttemptResponseViewModel.FromDto);
            return StatusCode(failure.StatusCode, failure);
        }

        var statusCode = result.Data.IsNewAttempt
            ? StatusCodes.Status201Created
            : StatusCodes.Status200OK;

        var message = result.Data.IsNewAttempt
            ? "Quiz attempt started successfully."
            : "An active attempt already exists for this quiz. Resume it.";

        var response = ResultMapper.Map(
            result,
            StartAttemptResponseViewModel.FromDto,
            successMessage: message,
            successStatusCode: statusCode);

        return StatusCode(response.StatusCode, response);
    }
}
