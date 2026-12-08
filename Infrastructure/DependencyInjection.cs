using exam_system.Common.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using exam_system.Infrastructure.Email;
using exam_system.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace exam_system.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();

            services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection(JwtSettings.SectionName))
                .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Issuer and Jwt:Audience are required.")
                .Validate(o => System.Text.Encoding.UTF8.GetByteCount(o.SigningKey ?? string.Empty) >= 32, "Jwt:SigningKey must be at least 32 bytes. Set it with user-secrets.")
                .Validate(o => o.AccessTokenMinutes > 0 && o.RefreshTokenDays > 0, "Jwt token lifetimes must be positive.")
                .ValidateOnStart();
            services.AddSingleton<IOtpService, MemoryCacheOtpService>();
            services.AddTransient<IEmailSender, SmtpEmailSender>();

            services.AddScoped<IAttemptFinalizationService, AttemptFinalizationService>();
            services.AddSingleton<AttemptAutoSubmissionScheduler>();
            services.AddSingleton<IAttemptAutoSubmissionScheduler>(sp => sp.GetRequiredService<AttemptAutoSubmissionScheduler>());
            services.AddHostedService(sp => sp.GetRequiredService<AttemptAutoSubmissionScheduler>());

            return services;
        }
    }
}