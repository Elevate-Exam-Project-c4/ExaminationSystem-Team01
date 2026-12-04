using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Diplomas.BrowseDiplomas.ViewModels;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Features.Shared.Results.exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Controllers
{
    // Student-only. TODO(EXAM-8): add [Authorize(Roles = "Student")] once authentication is merged.
    [ApiController]
    [Route("api/diplomas")]
    public class BrowseDiplomasController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BrowseDiplomasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<EndPointResponse<PaginatedResult<BrowseDiplomaViewModel>>>> Get(
            [FromQuery] PaginationRequest pagination, CancellationToken cancellationToken)
        {
            // The student is identified inside the handler (ICurrentUserService), not by anything in the request.
            var response = await _mediator.Send(new StudentBrowseDiplomasQuery(pagination.PageNumber, pagination.PageSize), cancellationToken);

            var result = ResultMapper.Map(ToViewModels(response));
            return StatusCode(result.StatusCode, result);
        }

        // TEMPORARY: uses only APIs that already exist. When the shared ToEndpoint extension is merged,
        private static RequestResponse<PaginatedResult<BrowseDiplomaViewModel>> ToViewModels(
            RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>> response)
        {
            // Check the outcome BEFORE touching Data: a failed response has no Data and reading it throws.
            if (!response.Success)
                return RequestResponse<PaginatedResult<BrowseDiplomaViewModel>>.Fail([.. response.Errors]);

            return RequestResponse<PaginatedResult<BrowseDiplomaViewModel>>.OK(
                new PaginatedResult<BrowseDiplomaViewModel>
                {
                    Items = response.Data.Items.Select(ToViewModel).ToList(),
                    PageNumber = response.Data.PageNumber,
                    PageSize = response.Data.PageSize,
                    TotalCount = response.Data.TotalCount
                });
        }

        private static BrowseDiplomaViewModel ToViewModel(StudentBrowseDiplomasDto d) => new()
        {
            Id = d.Id,
            Title = d.Title,
            Description = d.Description,
            IsEnrolled = d.IsEnrolled,
            PublishedQuizzesCount = d.PublishedQuizzesCount,
            AttemptedQuizzesCount = d.AttemptedQuizzesCount,
            PassedCount = d.PassedCount,
            Progress = d.Progress,
            IsCompleted = d.IsCompleted
        };
    }
}
