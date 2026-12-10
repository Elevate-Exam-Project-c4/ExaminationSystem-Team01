using exam_system.Features.Identity.ResetPassword.Commands;
using exam_system.Features.Identity.ResetPassword.ViewModels;
using exam_system.Features.Identity.Shared;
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
    [EnableRateLimiting(RateLimitPolicies.ResetPassword)]
    public class ResetPasswordController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ResetPasswordController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordViewModel model, CancellationToken ct)
        {
            var command = new ResetPasswordCommand(
                model.ResetToken ?? string.Empty,
                model.NewPassword ?? string.Empty,
                model.ConfirmPassword ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            if (result.Success)
            {
                Response.Headers.CacheControl = "no-store";

                RefreshTokenCookie.Delete(Response);
            }

            var response = ResultMapper.Map(
                result,
                successMessage: "Your password has been changed. Sign in with the new password.");

            return StatusCode(response.StatusCode, response);
        }
    }
}