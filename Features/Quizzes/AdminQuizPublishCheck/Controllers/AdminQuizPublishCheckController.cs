using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Controllers;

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

        var response = result.Success
            ? EndPointResponse<QuizReadinessResultViewModel>.OK(
                QuizReadinessResultViewModel.FromDto(result.Data), 200,
                result.Data.IsReady ? "Quiz is ready to be published." : "Quiz is not ready to be published.")
            
            : EndPointResponse<QuizReadinessResultViewModel>.Fail( 
                ResultMapper.GetFailureStatusCode(result.Errors), "Request failed", ResultMapper.MapErrors(result.Errors));

        return StatusCode(response.StatusCode, response);
    }
}

