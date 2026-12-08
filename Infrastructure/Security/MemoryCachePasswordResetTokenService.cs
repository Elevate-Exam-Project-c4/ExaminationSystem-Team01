using System.Security.Cryptography;
using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using exam_system.Features.Identity.Shared;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Infrastructure.Security
{
    public  class MemoryCachePasswordResetTokenService : IPasswordResetTokenService
    {
        private const int TokenBytes = 32;

        private readonly IMemoryCache _cache;

        private readonly object _issueLock = new();

        public MemoryCachePasswordResetTokenService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<IssuedPasswordResetToken> IssueAsync(
            string email, Guid userId, CancellationToken cancellationToken = default)
        {
            var token = Base64Url(RandomNumberGenerator.GetBytes(TokenBytes));
            var hash = RefreshTokenHasher.Hash(token);
            var expiresAt = DateTime.UtcNow.Add(PasswordResetPolicy.ResetTokenLifetime);

            lock (_issueLock)
            {
                var currentKey = CurrentKey(email);

                if (_cache.TryGetValue(currentKey, out string? previous) && !string.IsNullOrEmpty(previous))
                    _cache.Remove(TokenKey(previous));

                _cache.Set(TokenKey(hash), new TokenEntry(userId, expiresAt), PasswordResetPolicy.ResetTokenLifetime);
                _cache.Set(currentKey, hash, PasswordResetPolicy.ResetTokenLifetime);

                return Task.FromResult(new IssuedPasswordResetToken(token, expiresAt));
            }
        }

        public Task<Guid?> ConsumeAsync(string rawToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(rawToken))
                return Task.FromResult<Guid?>(null);

            var hash = RefreshTokenHasher.Hash(rawToken.Trim());
            var key = TokenKey(hash);

            lock (_issueLock)
            {
                if (!_cache.TryGetValue(key, out TokenEntry? entry) || entry is null)
                    return Task.FromResult<Guid?>(null);

                _cache.Remove(key);

                return Task.FromResult<Guid?>(entry.ExpiresAt > DateTime.UtcNow ? entry.UserId : null);
            }
        }

        public Task InvalidateAsync(string email, CancellationToken cancellationToken = default)
        {
            var currentKey = CurrentKey(email);

            lock (_issueLock)
            {
                if (_cache.TryGetValue(currentKey, out string? hash) && !string.IsNullOrEmpty(hash))
                    _cache.Remove(TokenKey(hash));

                _cache.Remove(currentKey);
            }

            return Task.CompletedTask;
        }

        private static string TokenKey(string hash) => $"pwreset:token:{hash}";

        private static string CurrentKey(string email) => $"pwreset:current:{email.Trim().ToLowerInvariant()}";

        private static string Base64Url(byte[] bytes)
            => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        private sealed class TokenEntry
        {
            public TokenEntry(Guid userId, DateTime expiresAt)
            {
                UserId = userId;
                ExpiresAt = expiresAt;
            }

            public Guid UserId { get; }
            public DateTime ExpiresAt { get; }
        }
    }
}