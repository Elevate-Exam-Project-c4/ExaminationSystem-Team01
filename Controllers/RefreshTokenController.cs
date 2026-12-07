using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public  class RefreshTokenController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RefreshTokenController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(EndPointResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(CancellationToken ct)
        {
            var raw = Request.Cookies[RefreshTokenCookie.Name];

            var result = await _mediator.Send(new RefreshTokenCommand(raw ?? string.Empty), ct);

            if (result.Success)
            {
                Response.Headers.CacheControl = "no-store";
                RefreshTokenCookie.Append(Response, result.Data.RefreshToken, result.Data.RefreshTokenExpiresAt);
            }
            else
            {
                RefreshTokenCookie.Delete(Response);
            }

            var response = ResultMapper.Map(
                result,
                tokens => new LoginResponseDto(tokens.AccessToken, tokens.AccessTokenExpiresAt, tokens.Role),
                successMessage: "Token refreshed successfully.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
