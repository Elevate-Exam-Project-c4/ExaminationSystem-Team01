using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results.exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    // Admin-only. TODO(EXAM-8): add [Authorize(Roles = "Admin")] attribute once authentication is merged.
    [ApiController]
    [Route("api/[controller]")]
    public class DiplomaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiplomaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDiplomaViewModel viewModel, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateDiplomaCommand(viewModel.Title, viewModel.Description), cancellationToken);

            var response = ResultMapper.Map(
                result, "Diploma created successfully", 201);

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet]
        public async Task<ActionResult> GetAll(
            [FromQuery] PaginationRequest pagination, CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetDiplomaAdminQuery(pagination.PageNumber, pagination.PageSize), cancellationToken);
            var response = ResultMapper.Map(result, "Diplomas retrieved successfully", 200);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetDiplomaDetailAdminQuery(id), cancellationToken);
            var response = ResultMapper.Map(result, "Diploma retrieved successfully", 200);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, UpdateDiplomaViewModel viewModel, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateDiplomaCommand(id, viewModel.Title, viewModel.Description), cancellationToken);
            var response = ResultMapper.Map(result, "Diploma updated successfully", 200);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteDiplomaCommand(id), cancellationToken);
            var response = ResultMapper.Map(result, "Diploma deleted successfully", 200);
            return StatusCode(response.StatusCode, response);
        }
    }

}
