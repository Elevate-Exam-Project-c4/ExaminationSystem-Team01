using exam_system.Common.Constants;
using exam_system.Features.Quizzes.StudentGetQuizDetail.Orchestrators;
using exam_system.Features.Quizzes.StudentGetQuizDetail.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Student)]
[Route("api/quizzes/{quizId:guid}")]
public sealed class StudentGetQuizDetailController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentGetQuizDetailController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<EndPointResponse<StudentQuizDetailViewModel>>> GetQuizDetail(
        [FromRoute] Guid quizId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new StudentGetQuizDetailOrchestratorQuery(quizId), cancellationToken);
        var response = ResultMapper.Map(
            result,
            StudentQuizDetailViewModel.FromDto,
            successMessage: "Quiz details retrieved successfully.",
            successStatusCode: StatusCodes.Status200OK);

        return StatusCode(response.StatusCode, response);
    }
}
