using exam_system.Common.Interfaces;
using exam_system.Infrastructure.Email;
using exam_system.Infrastructure.Security;

namespace exam_system.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();

            services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));

            services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
            services.AddSingleton<IOtpService, MemoryCacheOtpService>();
            services.AddTransient<IEmailSender, SmtpEmailSender>();

            return services;
        }
    }
}