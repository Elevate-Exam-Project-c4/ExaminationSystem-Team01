using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Infrastructure.Security
{
  
    public sealed class MemoryCacheOtpService : IOtpService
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

                var upperBound = (int)Math.Pow(10, CodeLength);
                var code = RandomNumberGenerator.GetInt32(0, upperBound)
                    .ToString($"D{CodeLength}", CultureInfo.InvariantCulture);

                _cache.Set(key, new OtpEntry(Hash(email, purpose, code), now + OtpPolicy.Lifetime), OtpPolicy.Lifetime);

                return Task.FromResult(OtpIssueResult.WithCode(code));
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
                if (entry.Finished)
                    return Task.FromResult(OtpVerificationResult.NotFound);

               
                if (entry.FailedAttempts >= OtpPolicy.MaxFailedAttempts)
                    return Task.FromResult(OtpVerificationResult.TooManyAttempts);

                var submitted = Hash(email, purpose, code ?? string.Empty);

                if (CryptographicOperations.FixedTimeEquals(submitted, entry.CodeHash)) // same time of compare to avoid attak
                {
                    entry.Finished = true;
                    _cache.Remove(key);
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

                _cache.Remove(key);
            }

            return Task.CompletedTask;
        }

        private byte[] Hash(string email, OtpPurpose purpose, string code)
            => HMACSHA256.HashData(
                _hashKey,
                Encoding.UTF8.GetBytes($"{(int)purpose}:{NormalizeEmail(email)}:{code}"));

        private static string CacheKey(string email, OtpPurpose purpose)
            => $"otp:{(int)purpose}:{NormalizeEmail(email)}";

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
    }
}