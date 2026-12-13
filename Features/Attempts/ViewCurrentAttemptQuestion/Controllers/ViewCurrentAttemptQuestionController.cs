using exam_system.Common.Constants;
using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Queries;
using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Student)]
[Route("api/attempts/{attemptId:guid}")]
public sealed class ViewCurrentAttemptQuestionController : ControllerBase
{
    private readonly IMediator _mediator;

    public ViewCurrentAttemptQuestionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("current-question")]
    public async Task<ActionResult<EndPointResponse<CurrentAttemptQuestionResponseViewModel>>> GetCurrentQuestion(
        [FromRoute] Guid attemptId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCurrentAttemptQuestionQuery(attemptId), cancellationToken);

        var response = ResultMapper.Map(
            result,
            CurrentAttemptQuestionResponseViewModel.FromDto,
            successMessage: "Current attempt question retrieved successfully.",
            successStatusCode: StatusCodes.Status200OK);

        return StatusCode(response.StatusCode, response);
    }
}
