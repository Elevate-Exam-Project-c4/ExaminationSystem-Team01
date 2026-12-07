using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Orchestrators;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin/diplomas/{diplomaId:guid}/quizzes")]
public sealed class AdminBrowseQuizzesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminBrowseQuizzesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> BrowseQuizzes([FromRoute] Guid diplomaId, [FromQuery] BrowseQuizzesRequestViewModel request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new BrowseQuizzesOrchestratorCommand(diplomaId, request.ToDto()), cancellationToken);

        var response = result.Success
            ? EndPointResponse<PaginatedResult<QuizListItemViewModel>>.OK(
                QuizListItemViewModel.FromPagedDto(result.Data), 200 , "Quizzes retrieved successfully.")
            : EndPointResponse<PaginatedResult<QuizListItemViewModel>>.Fail(
                ResultMapper.GetFailureStatusCode(result.Errors), "Request failed", ResultMapper.MapErrors(result.Errors));

        return StatusCode(response.StatusCode, response);
    }
}
