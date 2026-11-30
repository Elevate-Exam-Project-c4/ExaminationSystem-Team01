using exam_system.Features.Choices.AdminCreateChoice;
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
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ChoiceController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ChoiceController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] string text)
        {
            RequestResponse<Guid> response = await _mediator.Send(new CreateChoiceCommand(text));
            EndPointResponse<Guid> result = ResultMapper.Map(
                response,
                successMessage: "Choice created successfully.",
                successStatusCode: 201);

             return StatusCode(result.StatusCode, result);
        }

        // PUT api/<ChoiceController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ChoiceController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
