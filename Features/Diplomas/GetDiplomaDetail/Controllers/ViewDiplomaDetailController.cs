using exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;
using exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Controllers
{
    
    [ApiController]
    
    [Route("api/diplomas")]
    [Authorize(Roles = "Student")]
    public class ViewDiplomaDetailController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ViewDiplomaDetailController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("{diplomaId:guid}")]
        public async Task<ActionResult<EndPointResponse<DiplomaDetailViewModel>>> GetDiplomaDetail(
            Guid diplomaId, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new StudentDiplomaDetailOrchestrator(diplomaId), cancellationToken);
            var result = ResultMapper.Map(
                response,
                dto => new DiplomaDetailViewModel
                {
                    Id = dto.Id,
                    Title = dto.Title,
                    Description = dto.Description,
                    IsEnrolled = dto.IsEnrolled,
                    Quizzes = dto.Quizzes.Select(q => new QuizSummaryViewModel
                    {
                        Id = q.Id,
                        Title = q.Title,
                        Instructions = q.Instructions,
                        QuestionCount = q.QuestionCount,
                        StartDate = q.StartDate,
                        EndDate = q.EndDate,
                        DurationInMinutes = q.DurationInMinutes,
                        PassScore = q.PassScore,
                        BestScore = q.BestScore,
                        RemainingAttempts = q.RemainingAttempts,
                        Availability = q.Availability.ToString(),
                        CanStart = q.CanStart,
                        StartBlockReason = q.StartBlockReason?.ToString(),
                        CanResume = q.CanResume,
                        ActiveAttemptId = q.ActiveAttemptId
                    }).ToList()
                },
                successMessage: "Diploma details retrieved successfully.",
                successStatusCode: StatusCodes.Status200OK);
            return StatusCode(result.StatusCode, result);
        }
    
    }
}
