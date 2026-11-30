using exam_system.Features.Choices.AdminCreateChoice;
using exam_system.Features.Choices.GetChoices;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Features.Shared.Results.exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace exam_system.Controlletrs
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
        // GET: api/<ChoiceController>
        [HttpGet]
        public async Task<ActionResult<EndPointResponse<PaginatedResult<ChoiceViewModel>>>> Get(string? search , PaginationRequest paginationRequest)
        {
            // ChoiceViewModel should be Dto
            RequestResponse<PaginatedResult<ChoiceViewModel>> response = await _mediator.Send(new GetChoicesQuery(search ?? "", paginationRequest));
            EndPointResponse<PaginatedResult<ChoiceViewModel>> result = ResultMapper.Map(response);
            return StatusCode(result.StatusCode, result);
        }

        //// GET api/<ChoiceController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        // POST api/<ChoiceController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] string text)
        {
            RequestResponse<Guid> response = await _mediator.Send(new CreateChoiceCommand(text));
            EndPointResponse<Guid> result = ResultMapper.Map(response);

             return StatusCode(result.StatusCode, result);
        }

        //// PUT api/<ChoiceController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<ChoiceController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
