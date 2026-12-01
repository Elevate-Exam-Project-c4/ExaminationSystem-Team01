using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Register.ViewModels;
using exam_system.Features.Shared.Results;
using exam_system.Infrastructure.RateLimiting;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/auth")]
    [EnableRateLimiting(RateLimitPolicies.Register)]
    public sealed class RegisterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RegisterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(EndPointResponse<RegisterResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Register([FromBody]RegisterViewModel model ,CancellationToken ct)
        {
            var command = new RegisterCommand(model.FullName??string.Empty,model.Email??string.Empty,model.Password??string.Empty);

            var result = await _mediator.Send(command, ct);

            var response = ResultMapper.Map(result, successMessage: "Registeration Successful " + "Check Your Email For Code", successStatusCode: StatusCodes.Status201Created);

            return StatusCode(response.StatusCode, response);

        }

      
    }
}