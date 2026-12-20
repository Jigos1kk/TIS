using System.ComponentModel.DataAnnotations;
using Duende.IdentityServer.Models;
using IdentityProvider.Infrastructure.IdentityServer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityProvider.Web.Controllers.Api;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/identity-server")]
public sealed class IdentityServerAdminController : ControllerBase
{
    private readonly IdentityServerConfigurationService _configurationService;

    public IdentityServerAdminController(IdentityServerConfigurationService configurationService)
    {
        _configurationService = configurationService;
    }

    [HttpGet("clients")]
    public Task<IReadOnlyCollection<Client>> GetClients(CancellationToken cancellationToken) =>
        _configurationService.GetClientsAsync(cancellationToken);

    [HttpPost("clients")]
    public async Task<IActionResult> CreateClient(CreateClientRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var client = new Client
            {
                ClientId = request.ClientId,
                ClientName = request.ClientName,
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = request.RequirePkce,
                RequireClientSecret = request.RequireClientSecret,
                RedirectUris = request.RedirectUris.ToHashSet(),
                PostLogoutRedirectUris = request.PostLogoutRedirectUris.ToHashSet(),
                AllowedScopes = request.AllowedScopes.ToHashSet(),
                AllowOfflineAccess = request.AllowOfflineAccess,
                AccessTokenLifetime = request.AccessTokenLifetime
            };

            if (!string.IsNullOrWhiteSpace(request.ClientSecret))
            {
                client.ClientSecrets.Add(new Secret(request.ClientSecret.Sha256()));
            }

            await _configurationService.CreateClientAsync(client, cancellationToken);
            return CreatedAtAction(nameof(GetClients), new { clientId = client.ClientId }, client);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Detail = exception.Message });
        }
    }

    [HttpDelete("clients/{clientId}")]
    public async Task<IActionResult> DeleteClient(string clientId, CancellationToken cancellationToken) =>
        await _configurationService.DeleteClientAsync(clientId, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("identity-resources")]
    public Task<IReadOnlyCollection<IdentityResource>> GetIdentityResources(CancellationToken cancellationToken) =>
        _configurationService.GetIdentityResourcesAsync(cancellationToken);

    [HttpPost("identity-resources")]
    public async Task<IActionResult> CreateIdentityResource(CreateIdentityResourceRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var resource = await _configurationService.CreateIdentityResourceAsync(
                new IdentityResource(request.Name, request.DisplayName, request.UserClaims), cancellationToken);
            return Created($"api/admin/identity-server/identity-resources/{resource.Name}", resource);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Detail = exception.Message });
        }
    }

    [HttpGet("api-scopes")]
    public Task<IReadOnlyCollection<ApiScope>> GetApiScopes(CancellationToken cancellationToken) =>
        _configurationService.GetApiScopesAsync(cancellationToken);

    [HttpPost("api-scopes")]
    public async Task<IActionResult> CreateApiScope(CreateApiScopeRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var scope = await _configurationService.CreateApiScopeAsync(
                new ApiScope(request.Name, request.DisplayName, request.UserClaims), cancellationToken);
            return Created($"api/admin/identity-server/api-scopes/{scope.Name}", scope);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Detail = exception.Message });
        }
    }

    [HttpGet("api-resources")]
    public Task<IReadOnlyCollection<ApiResource>> GetApiResources(CancellationToken cancellationToken) =>
        _configurationService.GetApiResourcesAsync(cancellationToken);

    [HttpPost("api-resources")]
    public async Task<IActionResult> CreateApiResource(CreateApiResourceRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var resource = new ApiResource(request.Name, request.DisplayName, request.UserClaims)
            {
                Scopes = request.Scopes.ToHashSet()
            };
            var createdResource = await _configurationService.CreateApiResourceAsync(resource, cancellationToken);
            return Created($"api/admin/identity-server/api-resources/{createdResource.Name}", createdResource);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Detail = exception.Message });
        }
    }
}

public sealed class CreateClientRequest
{
    [Required, StringLength(200)] public string ClientId { get; set; } = string.Empty;
    [Required, StringLength(200)] public string ClientName { get; set; } = string.Empty;
    public bool RequirePkce { get; set; } = true;
    public bool RequireClientSecret { get; set; } = true;
    public string? ClientSecret { get; set; }
    public string[] RedirectUris { get; set; } = [];
    public string[] PostLogoutRedirectUris { get; set; } = [];
    public string[] AllowedScopes { get; set; } = [];
    public bool AllowOfflineAccess { get; set; }
    [Range(60, 86400)] public int AccessTokenLifetime { get; set; } = 3600;
}

public sealed class CreateIdentityResourceRequest
{
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(200)] public string DisplayName { get; set; } = string.Empty;
    public string[] UserClaims { get; set; } = [];
}

public sealed class CreateApiScopeRequest
{
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(200)] public string DisplayName { get; set; } = string.Empty;
    public string[] UserClaims { get; set; } = [];
}

public sealed class CreateApiResourceRequest
{
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(200)] public string DisplayName { get; set; } = string.Empty;
    public string[] Scopes { get; set; } = [];
    public string[] UserClaims { get; set; } = [];
}
