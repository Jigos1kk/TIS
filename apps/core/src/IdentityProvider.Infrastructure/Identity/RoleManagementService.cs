using IdentityProvider.Application.Abstractions;
using IdentityProvider.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.Identity;

public sealed class RoleManagementService : IRoleManagementService
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly ILogger<RoleManagementService> _logger;

    public RoleManagementService(
        RoleManager<IdentityRole> roleManager,
        UserManager<AppUser> userManager,
        ILogger<RoleManagementService> logger)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<string>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(_roleManager.Roles
            .Select(role => role.Name!)
            .OrderBy(name => name)
            .ToArray());
    }

    public async Task<AccountOperationResult> CreateRoleAsync(string roleName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalizedRoleName = roleName.Trim();
        if (string.IsNullOrWhiteSpace(normalizedRoleName))
        {
            return AccountOperationResult.Failure(["Role name is required."]);
        }

        if (await _roleManager.RoleExistsAsync(normalizedRoleName))
        {
            return AccountOperationResult.Failure(["Role already exists."]);
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(normalizedRoleName));
        if (!result.Succeeded)
        {
            return AccountOperationResult.Failure(result.Errors.Select(error => error.Description));
        }

        _logger.LogInformation("Role {RoleName} created", normalizedRoleName);
        return AccountOperationResult.Success();
    }

    public async Task<AccountOperationResult> AssignRoleAsync(string email, string roleName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            return AccountOperationResult.Failure(["User was not found."]);
        }

        if (!await _roleManager.RoleExistsAsync(roleName.Trim()))
        {
            return AccountOperationResult.Failure(["Role was not found."]);
        }

        var result = await _userManager.AddToRoleAsync(user, roleName.Trim());
        if (!result.Succeeded)
        {
            return AccountOperationResult.Failure(result.Errors.Select(error => error.Description));
        }

        _logger.LogInformation("Role {RoleName} assigned to user {UserId}", roleName, user.Id);
        return AccountOperationResult.Success();
    }

    public async Task<IReadOnlyCollection<string>> GetUserRolesAsync(string email, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            return Array.Empty<string>();
        }

        var roles = await _userManager.GetRolesAsync(user);
        return roles.ToArray();
    }
}
