using exam_system.Common.Constants;
using exam_system.Features.Choices.configureQuestionChoice;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Route("api/questions")]
    [ApiController]
    [Authorize(Roles = AppRoles.Admin)]
    public class QuestionChoiceController : ControllerBase
    {
        private IMediator _mediator;
        public QuestionChoiceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}


        //[HttpGet("{id}/choices")]
        //public string Get(int id)
        //{
        //    return "value";
        //}


        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}


        [HttpPut("{id}/choices")]
        public async Task<IActionResult> Put(Guid id, [FromBody] QuestionChoiceConfigurationRequestViewModel vm)
        {
            RequestResponse response = await _mediator.Send(new configureQuestionChoiceOrchestrator(id, vm.ChoiceIds, vm.CorrectChoiceId));
            EndPointResponse result = ResultMapper.Map(response);

            return StatusCode(result.StatusCode, result);

        }


        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
