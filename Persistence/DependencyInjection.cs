using Microsoft.EntityFrameworkCore;

using exam_system.Common.Interfaces;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using exam_system.Persistence.Implementation;
using exam_system.Persistence.Interceptors;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<AuditingSaveChangesInterceptor>();
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            );

            options.AddInterceptors(
                serviceProvider.GetRequiredService<AuditingSaveChangesInterceptor>()
            );
        });
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>)
        );

        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddDbContext<AppDbContext>(options =>
     options.UseSqlServer(
         configuration.GetConnectionString("DefaultConnection"),
         sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name)
     ));
        return services;
    }
}