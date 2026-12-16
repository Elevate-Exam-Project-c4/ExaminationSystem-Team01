using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin/quizzes/{quizId:guid}")]
public sealed class AdminQuizPublishCheckController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminQuizPublishCheckController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("readiness")]
    public async Task<IActionResult> CheckReadiness([FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetQuizReadinessQuery(quizId), cancellationToken);

        var message = result.Success && result.Data.IsReady ? "Quiz is ready to be published." : "Quiz is not ready to be published.";

        var response = ResultMapper.Map(result, QuizReadinessResultViewModel.FromDto, successMessage: message);

        return StatusCode(response.StatusCode, response);
    }
}

