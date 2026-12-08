using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.ViewModels;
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
    [EnableRateLimiting(RateLimitPolicies.ForgotPassword)]
    public  class ForgotPasswordController : ControllerBase
    {
        private const string NeutralMessage = "If this email is registered, a code has been sent.";

        private readonly IMediator _mediator;

        public ForgotPasswordController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordViewModel model, CancellationToken ct)
        {
            var command = new ForgotPasswordCommand(model.Email ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            var response = ResultMapper.Map(result, successMessage: NeutralMessage);

            return StatusCode(response.StatusCode, response);
        }
    }
}