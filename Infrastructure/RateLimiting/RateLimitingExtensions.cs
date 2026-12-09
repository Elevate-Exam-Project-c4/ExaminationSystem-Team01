using System.Threading.RateLimiting;
using exam_system.Features.Shared.Results;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Infrastructure.RateLimiting
{
    public static class RateLimitPolicies
    {
        public const string Register = "register";

        public const string ResendOtp = "ResendOtp";

        public const string VerifyEmailOtp = "VerifyEmailOtp";

        public const string Login = "Login";

        public const string ForgotPassword = "ForgotPassword";

        public const string VerifyPasswordResetOtp = "VerifyPasswordResetOtp";

        public const string ResetPassword = "ResetPassword";

        public const string ResendPasswordResetOtp = "ResendPasswordResetOtp";
    }

    public static class RateLimitingExtensions
    {
        public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, cancellationToken) =>
                {
                    var http = context.HttpContext;
                    http.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        http.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();

                    var body = EndPointResponse.Fail(
                        StatusCodes.Status429TooManyRequests,
                        "Request failed",
                        [new EndpointError(
                            "RateLimit.Exceeded",
                            "Too many requests. Please try again later.",
                            ErrorType.TooManyRequests.ToString())]);

                    await http.Response.WriteAsJsonAsync(body, cancellationToken);
                };

                options.AddPolicy(RateLimitPolicies.Register, http => PerClientIp(http, permitLimit: 10, TimeSpan.FromMinutes(10)));
                options.AddPolicy(RateLimitPolicies.ResendOtp, http => PerClientIp(http, permitLimit: 5, TimeSpan.FromMinutes(10)));
                options.AddPolicy(RateLimitPolicies.VerifyEmailOtp, http => PerClientIp(http, permitLimit: 10, TimeSpan.FromMinutes(10)));
                options.AddPolicy(RateLimitPolicies.Login, http => PerClientIp(http, permitLimit: 10, TimeSpan.FromMinutes(1)));
                options.AddPolicy(RateLimitPolicies.ForgotPassword, http => PerClientIp(http, permitLimit: 5, TimeSpan.FromMinutes(10)));
                options.AddPolicy(RateLimitPolicies.VerifyPasswordResetOtp, http => PerClientIp(http, permitLimit: 10, TimeSpan.FromMinutes(10)));
                options.AddPolicy(RateLimitPolicies.ResetPassword, http => PerClientIp(http, permitLimit: 10, TimeSpan.FromMinutes(10)));
                options.AddPolicy(RateLimitPolicies.ResendPasswordResetOtp, http => PerClientIp(http, permitLimit: 5, TimeSpan.FromMinutes(10)));
            });

            return services;
        }

        private static RateLimitPartition<string> PerClientIp(HttpContext http, int permitLimit, TimeSpan window) => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = window,
                    QueueLimit = 0,
                    AutoReplenishment = true
                });
    }
}