using IdentityProvider.Application.DTOs;

namespace IdentityProvider.Application.Abstractions;

public interface IAccountService
{
    Task<AppUserDto?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<AccountOperationResult> ChangePasswordAsync(
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default);
}

public sealed record AppUserDto(string Id, string Email, string UserName);
