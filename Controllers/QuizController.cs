using exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Route("api/Quiz")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private IMediator _mediator;
        public QuizController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuiz([FromRoute] Guid quizId)
        {
            var result = await _mediator.Send(new DeleteQuizOrchestrator(quizId));

            var response = ResultMapper.Map(
                result,
                successMessage: "Quiz deleted successfully.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
