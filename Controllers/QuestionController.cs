using exam_system.Features.Questions.CreateQuestion.Commands;
using exam_system.Features.Questions.CreateQuestion.ViewModels;
using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Questions.DeleteQuestion.Orchestrators;
using exam_system.Features.Questions.GetAllQuestions.Queries;
using exam_system.Features.Questions.GetAllQuestions.ViewModels;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Questions.GetQuestionById.ViewModels;
using exam_system.Features.Questions.UpdateQuestions.Commands;
using exam_system.Features.Questions.UpdateQuestions.Orchestrators;
using exam_system.Features.Questions.UpdateQuestions.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuestionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequest pagination,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllQuestionsQuery(pagination),
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            data => new PaginatedResult<GetAllQuestionsViewModel>
            {
                Items = data.Items.Select(dto =>
                    new GetAllQuestionsViewModel
                    {
                        Context = dto.Context,
                        Explain = dto.Explain,
                        Status = dto.Status
                    }).ToList(),

                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
                TotalCount = data.TotalCount
            },
            successMessage: "Questions retrieved successfully");

        return StatusCode(response.StatusCode, response);
    }

    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetQuestionByIdQuery(id),
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            data => new GetQuestionByIdViewModel
            {
                Context = data.Context,
                Explain = data.Explain,
                Status = data.Status
            },
            successMessage: "Question retrieved successfully");

        return StatusCode(response.StatusCode, response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateQuestionViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var command = new CreateQuestionCommand(
            viewModel.Text,
            viewModel.Explanation ?? string.Empty,
            viewModel.Status);

        var result = await _mediator.Send(
            command,
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            successMessage: "Question created successfully",
            successStatusCode: 201);

        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateQuestionViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var command = new UpdateQuestionOrchestrator(
            id,
            viewModel.Text,
            viewModel.Explanation ?? string.Empty,
            viewModel.Status);

        var result = await _mediator.Send(
            command,
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            successMessage: "Question updated successfully");

        return StatusCode(response.StatusCode, response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteQuestionOrchestrator(id),
            cancellationToken);

        var response = ResultMapper.Map(
            result,
            successMessage: "Question deleted successfully");

        return StatusCode(response.StatusCode, response);
    }
}
