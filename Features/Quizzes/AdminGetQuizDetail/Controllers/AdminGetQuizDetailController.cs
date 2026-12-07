using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Controllers;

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

        var response = result.Success 
            ? EndPointResponse<QuizDetailViewModel>.OK(QuizDetailViewModel.FromDto(result.Data), 200 , "Quiz retrieved successfully.") 
            : EndPointResponse<QuizDetailViewModel>.Fail(ResultMapper.GetFailureStatusCode(result.Errors), "Request failed", ResultMapper.MapErrors(result.Errors));

        return StatusCode(response.StatusCode, response);
    }
}
