using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin/quizzes/{quizId:guid}")]
public sealed class AdminUnpublishQuizController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminUnpublishQuizController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("unpublish")]
    public async Task<IActionResult> UnpublishQuiz([FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UnpublishQuizOrchestratorCommand(quizId), cancellationToken);

        var message = result.Success && result.Data.AlreadyDraft ? "Quiz is already in draft status." : "Quiz unpublished successfully.";

        var response = ResultMapper.Map(result, UnpublishQuizViewModel.FromDto, successMessage: message);

        return StatusCode(response.StatusCode, response);
    }
}

