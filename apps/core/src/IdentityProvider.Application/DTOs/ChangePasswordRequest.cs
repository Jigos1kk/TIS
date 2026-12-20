namespace IdentityProvider.Application.DTOs;

public sealed record ChangePasswordRequest(
    string UserId,
    string CurrentPassword,
    string NewPassword);
