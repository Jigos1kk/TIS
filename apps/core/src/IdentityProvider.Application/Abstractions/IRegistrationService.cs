using IdentityProvider.Application.DTOs;

namespace IdentityProvider.Application.Abstractions;

public interface IRegistrationService
{
    Task<RegistrationResult> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken = default);
}
