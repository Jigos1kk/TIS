using Duende.IdentityServer.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.IdentityServer;

public static class IdentityServerDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityServerDatabaseInitializer");

        await provider.GetRequiredService<ConfigurationDbContext>().Database.MigrateAsync(cancellationToken);
        await provider.GetRequiredService<PersistedGrantDbContext>().Database.MigrateAsync(cancellationToken);

        logger.LogInformation("IdentityServer configuration and operational database migrations are applied");
    }
}
