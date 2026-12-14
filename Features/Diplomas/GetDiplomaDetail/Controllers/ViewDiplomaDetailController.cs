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
                DiplomaDetailViewModel.FromDto,
                successMessage: "Diploma details retrieved successfully.",
                successStatusCode: StatusCodes.Status200OK);
            return StatusCode(result.StatusCode, result);
        }
    
    }
}
