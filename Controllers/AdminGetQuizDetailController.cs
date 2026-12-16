using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin/quizzes/{quizId:guid}")]
public class AdminGetQuizDetailController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminGetQuizDetailController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetQuizDetail([FromRoute] Guid quizId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetQuizDetailQuery(quizId), cancellationToken);

        var response = ResultMapper.Map(result, QuizDetailViewModel.FromDto, successMessage: "Quiz retrieved successfully.");

        return StatusCode(response.StatusCode, response);
    }
}
