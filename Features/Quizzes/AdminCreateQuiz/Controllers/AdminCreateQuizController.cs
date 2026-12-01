using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminCreateQuiz.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResultMapper = exam_system.Features.Shared.Results.exam_system.Features.Shared.Results.ResultMapper;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.Admin)]
public class AdminCreateQuizController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminCreateQuizController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> CreateQuiz([FromRoute] Guid diplomaId, [FromBody] CreateQuizRequestViewModel request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateQuizOrchestratorCommand(diplomaId, request.ToDto()), cancellationToken);

        var mapped = result.Success? RequestResponse<int>.OK(result.Data) : RequestResponse<int>.Fail([.. result.Errors]);

        var response = ResultMapper.Map(mapped,"Quiz created successfully.",StatusCodes.Status201Created);

        return StatusCode(response.StatusCode, response);
    }
}
