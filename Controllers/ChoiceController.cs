using exam_system.Features.Choices.AdminCreateChoice;
using exam_system.Features.Choices.DeleteChoice;
using exam_system.Features.Choices.GetChoiceById;
using exam_system.Features.Choices.GetChoices;
using exam_system.Features.Choices.UpdateChoice;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Route("api/Choice")]
    [ApiController]
    public class ChoiceController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ChoiceController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpGet]
        public async Task<ActionResult<EndPointResponse<PaginatedResult<ChoiceViewModel>>>> Get(string? search ,[FromBody] PaginationRequest paginationRequest)
        { 
            RequestResponse<PaginatedResult<ChoiceDto>> response = await _mediator.Send(new GetChoicesQuery(search ?? "", paginationRequest));
            if(response.Success)
            {
                var result = EndPointResponse<PaginatedResult<ChoiceViewModel>>.OK(new PaginatedResult<ChoiceViewModel>
                {
                    Items = response.Data.Items.Select(c => new ChoiceViewModel { Id = c.Id, Text = c.Text }).ToList(),
                    PageNumber = response.Data.PageNumber,
                    PageSize = response.Data.PageSize,
                    TotalCount = response.Data.TotalCount
                });

                return StatusCode(result.StatusCode, result);
            }

            var failure = EndPointResponse<PaginatedResult<ChoiceViewModel>>
            .Fail(ResultMapper.GetFailureStatusCode(response.Errors), "Request failed", ResultMapper.MapErrors(response.Errors));

            return StatusCode(failure.StatusCode, failure);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            RequestResponse<ChoiceByIdDto> response = await _mediator.Send(new GetChoiceByIdQuery(id));
            if(response.Success)
            {
                var result = EndPointResponse<ChoiceByIdViewModel>.OK(new ChoiceByIdViewModel
                {
                    Id = response.Data.Id,
                    Text = response.Data.Text
                });
                return StatusCode(result.StatusCode, result);
            }

            var failure = EndPointResponse<ChoiceByIdViewModel>.Fail(
                ResultMapper.GetFailureStatusCode(response.Errors),
                "Request failed",
                ResultMapper.MapErrors(response.Errors)
            );
            return StatusCode(failure.StatusCode, failure);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] string text)
        {
            RequestResponse<Guid> response = await _mediator.Send(new CreateChoiceCommand(text));
            EndPointResponse<Guid> result = ResultMapper.Map(response);

             return StatusCode(result.StatusCode, result);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] string Text)
        {
            RequestResponse response = await _mediator.Send(new UpdateChoiceCommand(id, Text));
            EndPointResponse result = ResultMapper.Map(response);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            RequestResponse response = await _mediator.Send(new DeleteChoiceCommand(id));
            EndPointResponse result = ResultMapper.Map(response);
            return StatusCode(result.StatusCode, result);
        }
    }
}
