using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;
using exam_system.Features.Shared.Results;
using exam_system.Features.Shared.Results.exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.EnrollDiploma.Controllers
{
    // Student-only. TODO(EXAM-8): add [Authorize(Roles = "Student")] once authentication is merged.
    [ApiController]
    [Route("api/diplomas")]
    public class EnrollInDiplomaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnrollInDiplomaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{diplomaId:guid}/enroll")]
        public async Task<ActionResult<EndPointResponse<Guid>>> Enroll(
        Guid diplomaId, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new EnrollInDiplomaOrchestrator(diplomaId), cancellationToken);

            // TEMPORARY: uses only APIs that already exist. When the shared ToEndpoint extension is merged,
            // replace these lines with:  response.ToEndpoint(id => new EnrollInDiplomaViewModel { ... }, "message", 201)
            // Check the outcome BEFORE touching Data: a failed response has no Data and reading it throws.
            var mapped = response.Success
                ? RequestResponse<Guid>.OK(
                     response.Data)
                : RequestResponse<Guid>.Fail([.. response.Errors]);

            // Failures: 404 (diploma not visible), 409 (already enrolled), 401 (not signed in).
            var result = ResultMapper.Map(
                mapped,
                successMessage: "Enrolled in the diploma successfully.",
                successStatusCode: StatusCodes.Status201Created);

            return StatusCode(result.StatusCode, result);
        }
    }
}
