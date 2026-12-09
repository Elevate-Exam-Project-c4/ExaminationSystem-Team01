using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Interfaces.QuestionInterfaces;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using exam_system.Persistence.Implementation;
using exam_system.Persistence.Implementation.QuestionImplementation;
using exam_system.Persistence.Interceptors;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.Configure<SeedAdminSettings>(configuration.GetSection(SeedAdminSettings.SectionName));
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<AuditingSaveChangesInterceptor>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditingSaveChangesInterceptor>());
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IQuestionRepository, QuestionRepository>();

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Password.RequiredLength = PasswordPolicy.MinLength;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredUniqueChars = 1;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<AppDbContext>();

        return services;
    }
}