using Azure;
using exam_system.Controllers;
using exam_system.Features.Identity.VerifyPasswordResetOtp.Commands;
using exam_system.Features.Identity.VerifyPasswordResetOtp.DTOs;
using exam_system.Features.Identity.VerifyPasswordResetOtp.ViewModels;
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
    [EnableRateLimiting(RateLimitPolicies.VerifyPasswordResetOtp)]
    public class VerifyPasswordResetOtpController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VerifyPasswordResetOtpController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("verify-reset-otp")]
        [ProducesResponseType(typeof(EndPointResponse<PasswordResetTokenDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> VerifyResetOtp(
            [FromBody] VerifyPasswordResetOtpViewModel model, CancellationToken ct)
        {
            var command = new VerifyPasswordResetOtpCommand(
                model.Email ?? string.Empty,
                model.Code ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            var response = ResultMapper.Map(
                result,
                successMessage: "Code verified. Use the reset token to choose a new password.");

            if (result.Success)
                Response.Headers.CacheControl = "no-store";

            return StatusCode(response.StatusCode, response);
        }
    }
}