using IdentityProvider.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.Identity;

public static class IdentityBootstrapper
{
    private const string BootstrapKey = "initial-admin-v1";
    private const string AdminRole = "admin";

    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var dbContext = provider.GetRequiredService<AppDbContext>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityBootstrapper");

        await dbContext.Database.MigrateAsync(cancellationToken);

        var state = await dbContext.BootstrapStates.SingleOrDefaultAsync(
            item => item.Key == BootstrapKey,
            cancellationToken);
        if (state?.Completed == true)
        {
            return;
        }

        var configuration = provider.GetRequiredService<IConfiguration>();
        var email = configuration["BootstrapAdmin:Email"]?.Trim();
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Email and BootstrapAdmin:Password are required for the first startup.");
        }

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roleManager.RoleExistsAsync(AdminRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(AdminRole));
            EnsureSucceeded(roleResult, "admin role");
        }

        var userManager = provider.GetRequiredService<UserManager<AppUser>>();
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var userResult = await userManager.CreateAsync(admin, password);
            EnsureSucceeded(userResult, "bootstrap administrator");
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, AdminRole);
            EnsureSucceeded(roleResult, "admin role assignment");
        }

        state ??= new BootstrapState { Key = BootstrapKey };
        state.Completed = true;
        state.CompletedAt = DateTimeOffset.UtcNow;
        if (dbContext.Entry(state).State == EntityState.Detached)
        {
            dbContext.BootstrapStates.Add(state);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Initial administrator bootstrap completed");
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to create {operation}: {string.Join("; ", result.Errors.Select(error => error.Description))}");
        }
    }
}
