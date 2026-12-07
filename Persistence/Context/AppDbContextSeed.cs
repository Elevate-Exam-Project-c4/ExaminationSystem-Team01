using exam_system.Common.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using exam_system.Persistence.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace exam_system.Persistence.Context;

public static class AppDbContextSeed
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AppDbContextSeed));
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = provider.GetRequiredService<AppDbContext>();
        var settings = provider.GetRequiredService<IOptions<SeedAdminSettings>>().Value;

        await EnsureRoleAsync(roleManager, AppRoles.Admin, RoleConfiguration.AdminRoleId, logger);
        await EnsureRoleAsync(roleManager, AppRoles.Student, RoleConfiguration.StudentRoleId, logger);

        if (string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
        {
            logger.LogInformation("SeedAdmin is not configured, so no admin account was seeded.");
            return;
        }

        var email = settings.Email.Trim();

        var existing = await userManager.FindByEmailAsync(email);

        if (existing is not null)
        {
            var roles = await userManager.GetRolesAsync(existing);

            var isValidAdmin =
                existing.EmailConfirmed &&
                existing.Status == AccountStatus.Active &&
                roles.Count == 1 &&
                roles.Contains(AppRoles.Admin);

            if (!isValidAdmin)
            {
                throw new InvalidOperationException(
                    "The configured administrator account exists but is not a valid active Admin. " +
                    "Fix it through an authorized administrative setup; it is not promoted automatically.");
            }

            logger.LogInformation("Administrator provisioning is already complete.");
            return;
        }

        if (PasswordPolicy.ExceedsMaxBytes(settings.Password))
        {
            throw new InvalidOperationException(
                $"The configured admin password exceeds the {PasswordPolicy.MaxBytes}-byte limit.");
        }

        var admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = string.IsNullOrWhiteSpace(settings.FullName) ? "System Administrator" : settings.FullName.Trim(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Status = AccountStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var created = await userManager.CreateAsync(admin, settings.Password);

            if (!created.Succeeded)
            {
                var errors = string.Join("; ", created.Errors.Select(e => $"{e.Code}: {e.Description}"));
                logger.LogError("Seeding the admin account failed: {Errors}", errors);
                throw new InvalidOperationException($"Seeding the admin account failed: {errors}");
            }

            var assigned = await userManager.AddToRoleAsync(admin, AppRoles.Admin);

            if (!assigned.Succeeded)
            {
                var errors = string.Join("; ", assigned.Errors.Select(e => $"{e.Code}: {e.Description}"));
                logger.LogError("Assigning the Admin role failed: {Errors}", errors);
                throw new InvalidOperationException($"Assigning the Admin role failed: {errors}");
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        logger.LogInformation("Seeded the admin account {Email} with the {Role} role.", email, AppRoles.Admin);
    }

    private static async Task EnsureRoleAsync( RoleManager<IdentityRole<Guid>> roleManager,
        string roleName,
        Guid roleId,
        ILogger logger)
    {
        if (await roleManager.RoleExistsAsync(roleName))
            return;

        var created = await roleManager.CreateAsync(new IdentityRole<Guid>
        {
            Id = roleId,
            Name = roleName
        });

        if (!created.Succeeded)
        {
            var errors = string.Join("; ", created.Errors.Select(e => e.Code + ": " + e.Description));
            throw new InvalidOperationException("Creating the " + roleName + " role failed: " + errors);
        }

        logger.LogInformation("Created the {Role} role.", roleName);
    }
}