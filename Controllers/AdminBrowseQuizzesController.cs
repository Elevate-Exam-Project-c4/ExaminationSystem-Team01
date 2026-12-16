using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.Orchestrators;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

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

        var response = ResultMapper.Map(result, QuizListItemViewModel.FromPagedDto, successMessage: "Quizzes retrieved successfully.");

        return StatusCode(response.StatusCode, response);
    }
}
