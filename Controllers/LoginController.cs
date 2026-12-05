using Azure;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Identity.Login.ViewModels;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Controllers
{
    public sealed class LoginController : ControllerBase
    {
        private const string RefreshCookieName = "refreshToken";

        private readonly IMediator _mediator;

        public LoginController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(EndPointResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(EndPointResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model, CancellationToken ct)
        {
            var command = new LoginCommand(model.Email ?? string.Empty, model.Password ?? string.Empty);

            var result = await _mediator.Send(command, ct);

            if (result.Success)
            {
                Response.Headers.CacheControl = "no-store";

                Response.Cookies.Append(RefreshCookieName, result.Data.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,                                     
                    Secure = true,                                        
                    SameSite = SameSiteMode.Strict,                       
                    Expires = new DateTimeOffset(result.Data.RefreshTokenExpiresAt), 
                    Path = "/api/auth",                                  
                    IsEssential = true                                   
                });
            }

            var response = ResultMapper.Map(
                result,
                tokens => new LoginResponseDto(tokens.AccessToken, tokens.AccessTokenExpiresAt, tokens.Role),
                successMessage: "Logged in successfully.");

            return StatusCode(response.StatusCode, response);
        }
    }
}
