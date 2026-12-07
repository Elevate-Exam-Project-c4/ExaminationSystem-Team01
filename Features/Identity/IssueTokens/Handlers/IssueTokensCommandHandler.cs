using exam_system.Common.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.IssueTokens.Commands;
using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Infrastructure.Security;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace exam_system.Features.Identity.IssueTokens.Handlers
{
    public class IssueTokensCommandHandler : IRequestHandler<IssueTokensCommand, RequestResponse<IssuedTokensDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<Domain.Entities.Identity.RefreshToken> _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtSettings _settings;

        public IssueTokensCommandHandler(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<Domain.Entities.Identity.RefreshToken> refreshTokens,
            IUnitOfWork unitOfWork,
            IOptions<JwtSettings> options)
        {
            _userManager = userManager;
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
            _settings = options.Value;
        }

        public async Task<RequestResponse<IssuedTokensDto>> Handle(IssueTokensCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user is null)
                return RequestResponse<IssuedTokensDto>.Fail(Error.NotFound("User.NotFound", "User not found."));

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.Contains(AppRoles.Admin) ? AppRoles.Admin : roles.FirstOrDefault() ?? AppRoles.Student;

            var now = DateTime.UtcNow;
            var accessExpiresAt = now.AddMinutes(_settings.AccessTokenMinutes);
            var refreshExpiresAt = now.AddDays(_settings.RefreshTokenDays);

            var refreshToken = BuildRefreshToken();

            _refreshTokens.Add(new Domain.Entities.Identity.RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = RefreshTokenHasher.Hash(refreshToken),
                ExpiresAt = refreshExpiresAt
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<IssuedTokensDto>.OK(new IssuedTokensDto(
                BuildAccessToken(user, role, now, accessExpiresAt),
                accessExpiresAt,
                refreshToken,
                refreshExpiresAt,
                role));
        }

        private string BuildAccessToken(ApplicationUser user, string role, DateTime issuedAt, DateTime expiresAt)
        {
            var header = new Dictionary<string, object> { ["alg"] = "HS256", ["typ"] = "JWT" };

            var payload = new Dictionary<string, object>
            {
                ["sub"] = user.Id.ToString(),
                ["email"] = user.Email!,
                ["jti"] = Guid.NewGuid().ToString(),
                ["role"] = role,
                ["iss"] = _settings.Issuer,
                ["aud"] = _settings.Audience,
                ["iat"] = new DateTimeOffset(issuedAt).ToUnixTimeSeconds(),
                ["nbf"] = new DateTimeOffset(issuedAt).ToUnixTimeSeconds(),
                ["exp"] = new DateTimeOffset(expiresAt).ToUnixTimeSeconds()
            };

            var unsigned = Base64Url(JsonSerializer.SerializeToUtf8Bytes(header)) + "." + Base64Url(JsonSerializer.SerializeToUtf8Bytes(payload));
            var signature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_settings.SigningKey), Encoding.UTF8.GetBytes(unsigned));

            return unsigned + "." + Base64Url(signature);
        }

        private static string BuildRefreshToken() => Base64Url(RandomNumberGenerator.GetBytes(64));

        private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}