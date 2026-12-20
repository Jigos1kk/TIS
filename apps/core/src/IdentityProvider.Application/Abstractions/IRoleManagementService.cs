using IdentityProvider.Application.DTOs;

namespace IdentityProvider.Application.Abstractions;

public interface IRoleManagementService
{
    Task<IReadOnlyCollection<string>> GetRolesAsync(CancellationToken cancellationToken = default);

    Task<AccountOperationResult> CreateRoleAsync(string roleName, CancellationToken cancellationToken = default);

    Task<AccountOperationResult> AssignRoleAsync(string email, string roleName, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<string>> GetUserRolesAsync(string email, CancellationToken cancellationToken = default);
}
