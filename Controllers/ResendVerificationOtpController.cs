using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Identity.ResendVerificationOtp.ViewModels;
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
    [EnableRateLimiting(RateLimitPolicies.ResendOtp)]
    public sealed class ResendVerificationOtpController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ResendVerificationOtpController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("resend-otp")]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ResendOtp([FromBody] ResendVerificationOtpViewModel model, CancellationToken ct)
        {
            var command = new ResendVerificationOtpCommand(model.Email ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            var response = ResultMapper.Map(result, successMessage: "If the account is pending verification, a new code was sent to its email.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
