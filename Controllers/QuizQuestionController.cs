using exam_system.Common.Constants;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.ViewModels;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.ConfigureQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.ViewModels;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]
public class QuizQuestionController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuizQuestionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Add Question To Quiz
    [HttpPost]
    public async Task<IActionResult> AddQuestionToQuiz(
        [FromBody] AddQuestionToQuizViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var orchestrator = new AddQuestionToQuizOrchestrator(
            viewModel.QuestionId,
            viewModel.QuizId,
            viewModel.QuestionOrder);

        var result = await _mediator.Send(
            orchestrator,
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            successMessage: "Question added to quiz successfully",
            successStatusCode: 201);

        return StatusCode(response.StatusCode, response);
    }

    // Clear Quiz Questions
    [HttpDelete("Clear")]
    public async Task<IActionResult> ClearQuizQuestions(
        [FromBody] Guid quizId,
        CancellationToken cancellationToken)
    {
        var orchestrator = new ClearQuizQuestionsOrchestrator(
            quizId);

        var result = await _mediator.Send(
            orchestrator,
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            successMessage: "Quiz questions cleared successfully");

        return StatusCode(response.StatusCode, response);
    }

    // Delete Question From Quiz
    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteQuestionFromQuiz(
        [FromBody] DeleteQuestionFromQuizViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var orchestrator = new DeleteQuestionFromQuizOrchestrator(viewModel.QuestionId,viewModel.QuizId);

        var result = await _mediator.Send(orchestrator,cancellationToken);

        var response = ResultMapper.Map(
            result,
            successMessage: "Question deleted from quiz successfully");

        return StatusCode(response.StatusCode, response);
    }

    // Reorder Quiz Questions
    [HttpPut("ReOrder")]
    public async Task<IActionResult> ReOrderQuizQuestions(
        [FromBody] ReOrderQuizQuestionsViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var orchestrator = new ReOrderQuizQuestionsOrchestrator(
            viewModel.QuizId,
            viewModel.QuestionIds);

        var result = await _mediator.Send(orchestrator,cancellationToken);

        var response = ResultMapper.Map(
            result,
            data => data,
            successMessage: "Quiz questions reordered successfully");

        return StatusCode(response.StatusCode, response);
    }
    // Configure Quiz Questions
    [HttpPut("{quizId:guid}/questions")]
    public async Task<IActionResult> ConfigureQuizQuestions(
            Guid quizId,
            [FromBody] List<Guid> questionIds,
            CancellationToken cancellationToken)
    {
        var command = new ConfigureQuizQuestionsCommandOrchestrator(
            quizId,
            questionIds
        );

        var result = await _mediator.Send(
            command,
            cancellationToken
        );

        if (!result.Success)
        {
            return BadRequest(result.Errors);
        }

        return Ok(result.Data);
    }
}
