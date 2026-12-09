using exam_system.Features.Identity.ResendPasswordResetOtp.Commands;
using exam_system.Features.Identity.ResendPasswordResetOtp.ViewModels;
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
    [EnableRateLimiting(RateLimitPolicies.ResendPasswordResetOtp)]
    public class ResendPasswordResetOtpController : ControllerBase
    {
        private const string NeutralMessage = "If this email is registered, a new code has been sent.";

        private readonly IMediator _mediator;

        public ResendPasswordResetOtpController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("resend-reset-otp")]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ResendResetOtp(
            [FromBody] ResendPasswordResetOtpViewModel model, CancellationToken ct)
        {
            var command = new ResendPasswordResetOtpCommand(model.Email ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            var response = ResultMapper.Map(result, successMessage: NeutralMessage);

            return StatusCode(response.StatusCode, response);
        }
    }
}