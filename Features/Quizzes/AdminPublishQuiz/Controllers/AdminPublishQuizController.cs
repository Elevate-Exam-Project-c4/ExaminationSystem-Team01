using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminPublishQuiz.ViewModels;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Controllers;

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

        if (result.Success)
        {
            if (result.Data.Readiness is { IsReady: false } readinessData)
            {
                var checklistVm = QuizReadinessResultViewModel.FromDto(readinessData);
                var failedErrors = readinessData.Checks.Where(c => !c.Passed)
                    .Select(c => new EndpointError(
                        Code: c.Rule,
                        Description: c.Details ?? c.Description,
                        Type: ErrorType.Conflict.ToString(),
                        Field: null))
                    .ToArray();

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

            var publishData = result.Data.PublishResult!;
            var okResponse = EndPointResponse<PublishQuizViewModel>.OK(PublishQuizViewModel.FromDto(publishData), 200,
                publishData.AlreadyPublished ? "Quiz is already published." : "Quiz published successfully.");

            return StatusCode(okResponse.StatusCode, okResponse);
        }

        var failResponse = EndPointResponse<PublishQuizViewModel>.Fail(ResultMapper.GetFailureStatusCode(result.Errors),"Request failed",
            ResultMapper.MapErrors(result.Errors));

        return StatusCode(failResponse.StatusCode, failResponse);
    }
}

