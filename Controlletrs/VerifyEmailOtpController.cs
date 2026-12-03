using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Identity.VerifyEmailOtp.ViewModels;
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
    [EnableRateLimiting(RateLimitPolicies.VerifyEmailOtp)]
    public sealed class VerifyEmailOtpController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VerifyEmailOtpController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("verify-email-otp")]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyEmailOtpViewModel model, CancellationToken ct)
        {
            var command = new VerifyEmailOtpCommand(model.Email ?? string.Empty, model.Code ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            var response = ResultMapper.Map(result, successMessage: "Email verified successfully. You can now log in.");

            return StatusCode(response.StatusCode, response);
        }
    }
}