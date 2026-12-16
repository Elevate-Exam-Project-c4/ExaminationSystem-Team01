using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin/quizzes/{quizId:guid}")]
public class AdminUpdateQuizController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminUpdateQuizController(IMediator mediator) => _mediator = mediator;

    [HttpPut]
    public async Task<IActionResult> UpdateQuiz([FromRoute] Guid quizId, [FromBody] UpdateQuizRequestViewModel request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateQuizCommand(quizId, request.ToDto()), cancellationToken);

        var response = ResultMapper.Map(result, successMessage: "Quiz updated successfully.");

        return StatusCode(response.StatusCode, response);
    }
}
