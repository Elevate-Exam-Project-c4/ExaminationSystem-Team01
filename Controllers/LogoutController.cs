using exam_system.Features.Identity.Logout.Commands;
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
    [EnableRateLimiting(RateLimitPolicies.Login)]
    public  class LogoutController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LogoutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("logout")]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            var raw = Request.Cookies[RefreshTokenCookie.Name];

            var result = await _mediator.Send(new LogoutCommand(raw ?? string.Empty), ct);

            RefreshTokenCookie.Delete(Response);
            Response.Headers.CacheControl = "no-store";

            var response = ResultMapper.Map(result, "Logged out successfully.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
