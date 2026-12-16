using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;
using exam_system.Features.ReviewAttempt.DTOs;
using exam_system.Features.ReviewAttempt.Queries;
using exam_system.Features.ReviewAttempt.ViewModels;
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
    public class ReviewAttemptController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReviewAttemptController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // Review Attempt
        [HttpGet("{attemptId:guid}")]
        public async Task<IActionResult> ReviewAttempt(
            [FromRoute] Guid attemptId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ReviewAttemptOrchestrator(attemptId),
                cancellationToken);

            var response = ResultMapper.Map<AttemptReviewDto, ReviewAttemptViewModel>(
                result,
                dto => new ReviewAttemptViewModel
                {
                    TotalQuestions = dto.TotalQuestions,
                    AnsweredCount = dto.AnsweredCount,
                    UnansweredCount = dto.UnansweredCount,
                    Questions = dto.Questions
                    .Select(question => new ReviewQuestionViewModel
                    {
                        QuestionId = question.QuestionId,
                        QuestionNumber = question.QuestionNumber,
                        IsAnswered = question.IsAnswered
                    }).ToList()
                });
                    

            return StatusCode(response.StatusCode, response);
        }
    }
}
