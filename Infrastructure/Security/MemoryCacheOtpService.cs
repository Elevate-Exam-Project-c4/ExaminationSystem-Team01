using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Infrastructure.Security
{
    public class MemoryCacheOtpService : IOtpService
    {
        private const int CodeLength = 6;

        private readonly IMemoryCache _cache;

        private readonly byte[] _hashKey = RandomNumberGenerator.GetBytes(32);

        private readonly object _issueLock = new();

        public MemoryCacheOtpService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<OtpIssueResult> TryIssueAsync(
            string email, OtpPurpose purpose, CancellationToken cancellationToken = default)
        {
            var key = CacheKey(email, purpose);
            var now = DateTimeOffset.UtcNow;

            lock (_issueLock)
            {
                if (_cache.TryGetValue(key, out OtpEntry? current) && current is not null)
                {
                    lock (current)
                    {
                        if (!current.Finished && current.ExpiresAt > now)
                            return Task.FromResult(OtpIssueResult.AlreadyActive(current.ExpiresAt - now));

                        current.Finished = true;  // expired leftover
                    }
                }

                return Task.FromResult(Issue(key, email, purpose, now));
            }
        }

        public Task<OtpIssueResult> TryReissueAsync(
            string email, OtpPurpose purpose, TimeSpan cooldown, CancellationToken cancellationToken = default)
        {
            var key = CacheKey(email, purpose);
            var now = DateTimeOffset.UtcNow;

            lock (_issueLock)
            {
                // The resend window is its own entry, so it is read here and not from the code entry.
                if (LastIssuedAt(email, purpose) is { } lastIssuedAt && lastIssuedAt + cooldown > now)
                    return Task.FromResult(OtpIssueResult.AlreadyActive(lastIssuedAt + cooldown - now));

                if (_cache.TryGetValue(key, out OtpEntry? current) && current is not null)
                {
                    lock (current)
                    {
                        current.Finished = true;  // replaced by the new code
                    }
                }

                return Task.FromResult(Issue(key, email, purpose, now));
            }
        }

        public Task<OtpVerificationResult> VerifyAsync(
            string email, OtpPurpose purpose, string code, CancellationToken cancellationToken = default)
        {
            var key = CacheKey(email, purpose);

            if (!_cache.TryGetValue(key, out OtpEntry? entry) || entry is null)
                return Task.FromResult(OtpVerificationResult.NotFound);

            lock (entry)
            {
                if (entry.Finished || entry.ExpiresAt <= DateTimeOffset.UtcNow)
                    return Task.FromResult(OtpVerificationResult.Expired);

                if (entry.FailedAttempts >= OtpPolicy.MaxFailedAttempts)
                    return Task.FromResult(OtpVerificationResult.TooManyAttempts);

                var submitted = Hash(email, purpose, code ?? string.Empty);

                if (CryptographicOperations.FixedTimeEquals(submitted, entry.CodeHash)) // same time of compare to avoid attak
                {
                    // Kept as a spent entry instead of being deleted, so a second use of the same
                    // code reports Expired rather than looking like a code nobody ever asked for.
                    entry.Finished = true;
                    return Task.FromResult(OtpVerificationResult.Valid);
                }

                entry.FailedAttempts++;

                return Task.FromResult(
                    entry.FailedAttempts >= OtpPolicy.MaxFailedAttempts
                        ? OtpVerificationResult.TooManyAttempts
                        : OtpVerificationResult.Invalid);
            }
        }

        public Task InvalidateAsync(
            string email, OtpPurpose purpose, CancellationToken cancellationToken = default)
        {
            var key = CacheKey(email, purpose);

            lock (_issueLock)
            {
                if (_cache.TryGetValue(key, out OtpEntry? entry) && entry is not null)
                {
                    lock (entry)
                    {
                        entry.Finished = true;
                    }
                }

                // Only the code goes. The resend window stays, so a failed delivery cannot be used
                // to skip the 30-second interval.
                _cache.Remove(key);
            }

            return Task.CompletedTask;
        }

        // caller already holds _issueLock ..
        private OtpIssueResult Issue(string key, string email, OtpPurpose purpose, DateTimeOffset now)
        {
            var upperBound = (int)Math.Pow(10, CodeLength);
            var code = RandomNumberGenerator.GetInt32(0, upperBound)
                .ToString($"D{CodeLength}", CultureInfo.InvariantCulture);

            _cache.Set(
                key,
                new OtpEntry(Hash(email, purpose, code), now + OtpPolicy.Lifetime),
                OtpPolicy.Lifetime + OtpPolicy.ExpiryGrace);

            _cache.Set(
                CooldownKey(email, purpose),
                new ResendWindow(now),
                OtpPolicy.Lifetime + OtpPolicy.ExpiryGrace);

            return OtpIssueResult.WithCode(code);
        }

        private DateTimeOffset? LastIssuedAt(string email, OtpPurpose purpose)
            => _cache.TryGetValue(CooldownKey(email, purpose), out ResendWindow? window) && window is not null
                ? window.IssuedAt
                : null;

        private byte[] Hash(string email, OtpPurpose purpose, string code)
            => HMACSHA256.HashData(
                _hashKey,
                Encoding.UTF8.GetBytes($"{(int)purpose}:{NormalizeEmail(email)}:{code}"));

        private static string CacheKey(string email, OtpPurpose purpose)
            => $"otp:{(int)purpose}:{NormalizeEmail(email)}";

        private static string CooldownKey(string email, OtpPurpose purpose)
            => $"otp:cooldown:{(int)purpose}:{NormalizeEmail(email)}";

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private sealed class OtpEntry
        {
            public OtpEntry(byte[] codeHash, DateTimeOffset expiresAt)
            {
                CodeHash = codeHash;
                ExpiresAt = expiresAt;
            }

            public byte[] CodeHash { get; }
            public DateTimeOffset ExpiresAt { get; }
            public int FailedAttempts { get; set; }
            public bool Finished { get; set; }
        }

        private sealed class ResendWindow
        {
            public ResendWindow(DateTimeOffset issuedAt)
            {
                IssuedAt = issuedAt;
            }

            public DateTimeOffset IssuedAt { get; }
        }
    }
}