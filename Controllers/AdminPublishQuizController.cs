using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminPublishQuiz.ViewModels;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin/quizzes/{quizId:guid}")]
public sealed class AdminPublishQuizController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminPublishQuizController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("publish")]
    public async Task<IActionResult> PublishQuiz([FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new PublishQuizOrchestratorCommand(quizId), cancellationToken);

        if (result.Success && result.Data.Readiness is { IsReady: false } readinessData)
        {
            var checklistVm = QuizReadinessResultViewModel.FromDto(readinessData);
            var failedErrors = ResultMapper.MapErrors(
                readinessData.Checks.Where(c => !c.Passed).Select(c => Error.Conflict(c.Rule, c.Details ?? c.Description)).ToArray());

            var notReadyResponse = new EndPointResponse<QuizReadinessResultViewModel>
            {
                Success = false,
                StatusCode = 409,
                Message = "Quiz is not ready to be published.",
                Data = checklistVm,
                Errors = failedErrors
            };

            return StatusCode(notReadyResponse.StatusCode, notReadyResponse);
        }

        var message = result.Success && result.Data.PublishResult!.AlreadyPublished ? "Quiz is already published." : "Quiz published successfully.";

        var response = ResultMapper.Map(result, dto => PublishQuizViewModel.FromDto(dto.PublishResult!), successMessage: message);

        return StatusCode(response.StatusCode, response);
    }
}

