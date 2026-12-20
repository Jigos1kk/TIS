using IdentityProvider.Application.DTOs;

namespace IdentityProvider.Application.Abstractions;

public interface IAuthenticationService
{
    Task<AuthenticationResult> PasswordSignInAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task SignOutAsync(CancellationToken cancellationToken = default);
}
