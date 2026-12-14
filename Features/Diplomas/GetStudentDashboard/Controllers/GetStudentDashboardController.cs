using exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators;
using exam_system.Features.Diplomas.GetStudentDashboard.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Controllers
{
    [ApiController]
    [Route("api/students/me/dashboard")]
    [Authorize(Roles = "Student")]
    public class GetStudentDashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetStudentDashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]  // no stale dashboard
        public async Task<ActionResult<EndPointResponse<DashboardViewModel>>> Get(CancellationToken ct)
        {
            var response = await _mediator.Send(new GetStudentDashboardOrchestrator(), ct);

            var result = ResultMapper.Map(
                response,
                DashboardViewModel.FromDto,
                successMessage: "Dashboard retrieved successfully.");

            return StatusCode(result.StatusCode, result);
        }
    }
}
