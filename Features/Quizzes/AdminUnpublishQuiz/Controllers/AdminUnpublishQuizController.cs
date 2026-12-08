using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Controllers;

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

        var response = result.Success 
            ? EndPointResponse<UnpublishQuizViewModel>.OK( UnpublishQuizViewModel.FromDto(result.Data),200,
                result.Data.AlreadyDraft ? "Quiz is already in draft status." : "Quiz unpublished successfully.")
            
            : EndPointResponse<UnpublishQuizViewModel>.Fail(ResultMapper.GetFailureStatusCode(result.Errors), "Request failed",
                ResultMapper.MapErrors(result.Errors));

        return StatusCode(response.StatusCode, response);
    }
}

