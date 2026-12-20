namespace IdentityProvider.Application.DTOs;

public sealed record RegistrationRequest(
    string Email,
    string Password,
    string? UserName = null,
    string? FirstName = null,
    string? LastName = null);
