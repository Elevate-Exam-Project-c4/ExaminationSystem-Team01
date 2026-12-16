using exam_system.Features.AnswerQuestion.ConfigureAttemptQuestions.Orchestrators;
using exam_system.Features.AnswerQuestion.ConfigureAttemptQuestions.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Authorize(Roles = "Student")]
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerQuestionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AnswerQuestionController(IMediator mediator)
        {
            _mediator = mediator;    
        }
        // Configure Attempt Answer
        [HttpPut("ConfigureAttemptAnswer")]
        public async Task<IActionResult> ConfigureAttemptAnswer(
            [FromBody] ConfigureAttemptAnswerViewModel viewModel,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ConfigureAttemptAsnwerOrchestrator(viewModel.AttemptId,viewModel.QuestionId,
                viewModel.SelectedChoiceId),
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Attempt answer configured successfully");

            return StatusCode(response.StatusCode, response);
        }
    }
}
