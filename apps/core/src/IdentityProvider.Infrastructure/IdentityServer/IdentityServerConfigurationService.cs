using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Duende.IdentityServer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.IdentityServer;

public sealed class IdentityServerConfigurationService
{
    private readonly ConfigurationDbContext _dbContext;
    private readonly ILogger<IdentityServerConfigurationService> _logger;

    public IdentityServerConfigurationService(ConfigurationDbContext dbContext, ILogger<IdentityServerConfigurationService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<Client>> GetClientsAsync(CancellationToken cancellationToken = default)
    {
        var clients = await _dbContext.Clients
            .Include(client => client.AllowedGrantTypes)
            .Include(client => client.RedirectUris)
            .Include(client => client.PostLogoutRedirectUris)
            .Include(client => client.AllowedScopes)
            .Include(client => client.ClientSecrets)
            .ToListAsync(cancellationToken);

        return clients.Select(client => client.ToModel()).ToArray();
    }

    public async Task<Client?> GetClientAsync(string clientId, CancellationToken cancellationToken = default)
    {
        var client = await _dbContext.Clients
            .Include(item => item.AllowedGrantTypes)
            .Include(item => item.RedirectUris)
            .Include(item => item.PostLogoutRedirectUris)
            .Include(item => item.AllowedScopes)
            .Include(item => item.ClientSecrets)
            .SingleOrDefaultAsync(item => item.ClientId == clientId, cancellationToken);

        return client?.ToModel();
    }

    public async Task<Client> CreateClientAsync(Client client, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(client.ClientId);
        if (await _dbContext.Clients.AnyAsync(item => item.ClientId == client.ClientId, cancellationToken))
        {
            throw new InvalidOperationException($"Client '{client.ClientId}' already exists.");
        }

        _dbContext.Clients.Add(client.ToEntity());
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("IdentityServer client {ClientId} created", client.ClientId);
        return client;
    }

    public async Task<bool> DeleteClientAsync(string clientId, CancellationToken cancellationToken = default)
    {
        var client = await _dbContext.Clients.SingleOrDefaultAsync(item => item.ClientId == clientId, cancellationToken);
        if (client is null)
        {
            return false;
        }

        _dbContext.Clients.Remove(client);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("IdentityServer client {ClientId} deleted", clientId);
        return true;
    }

    public async Task<IReadOnlyCollection<IdentityResource>> GetIdentityResourcesAsync(CancellationToken cancellationToken = default)
    {
        var resources = await _dbContext.IdentityResources
            .Include(resource => resource.UserClaims)
            .ToListAsync(cancellationToken);
        return resources.Select(resource => resource.ToModel()).ToArray();
    }

    public async Task<IdentityResource> CreateIdentityResourceAsync(IdentityResource resource, CancellationToken cancellationToken = default)
    {
        if (await _dbContext.IdentityResources.AnyAsync(item => item.Name == resource.Name, cancellationToken))
        {
            throw new InvalidOperationException($"Identity resource '{resource.Name}' already exists.");
        }

        _dbContext.IdentityResources.Add(resource.ToEntity());
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Identity resource {ResourceName} created", resource.Name);
        return resource;
    }

    public async Task<IReadOnlyCollection<ApiScope>> GetApiScopesAsync(CancellationToken cancellationToken = default)
    {
        var scopes = await _dbContext.ApiScopes
            .Include(scope => scope.UserClaims)
            .ToListAsync(cancellationToken);
        return scopes.Select(scope => scope.ToModel()).ToArray();
    }

    public async Task<ApiScope> CreateApiScopeAsync(ApiScope scope, CancellationToken cancellationToken = default)
    {
        if (await _dbContext.ApiScopes.AnyAsync(item => item.Name == scope.Name, cancellationToken))
        {
            throw new InvalidOperationException($"API scope '{scope.Name}' already exists.");
        }

        _dbContext.ApiScopes.Add(scope.ToEntity());
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("API scope {ScopeName} created", scope.Name);
        return scope;
    }

    public async Task<IReadOnlyCollection<ApiResource>> GetApiResourcesAsync(CancellationToken cancellationToken = default)
    {
        var resources = await _dbContext.ApiResources
            .Include(resource => resource.Scopes)
            .Include(resource => resource.UserClaims)
            .Include(resource => resource.Secrets)
            .ToListAsync(cancellationToken);
        return resources.Select(resource => resource.ToModel()).ToArray();
    }

    public async Task<ApiResource> CreateApiResourceAsync(ApiResource resource, CancellationToken cancellationToken = default)
    {
        if (await _dbContext.ApiResources.AnyAsync(item => item.Name == resource.Name, cancellationToken))
        {
            throw new InvalidOperationException($"API resource '{resource.Name}' already exists.");
        }

        _dbContext.ApiResources.Add(resource.ToEntity());
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("API resource {ResourceName} created", resource.Name);
        return resource;
    }
}
