using exam_system.Common.Constants;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Route("api/admin/quizzes")]
    [ApiController]
    [Authorize(Roles = AppRoles.Admin)]
    public class QuizController : ControllerBase
    {
        private IMediator _mediator;
        public QuizController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuiz([FromRoute] Guid id)
        {
            var result = await _mediator.Send(new DeleteQuizOrchestrator(id));

            var response = ResultMapper.Map(
                result,
                successMessage: "Quiz deleted successfully.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
