namespace IdentityProvider.Application.DTOs;

public sealed record AuthenticationResult(
    bool Succeeded,
    bool IsLockedOut,
    bool RequiresTwoFactor,
    IReadOnlyCollection<string> Errors)
{
    public static AuthenticationResult Success() => new(true, false, false, Array.Empty<string>());

    public static AuthenticationResult Failure(
        IEnumerable<string> errors,
        bool isLockedOut = false,
        bool requiresTwoFactor = false) =>
        new(false, isLockedOut, requiresTwoFactor, errors.ToArray());
}
