namespace IdentityProvider.Application.DTOs;

public sealed record RegistrationResult(
    bool Succeeded,
    string? UserId,
    IReadOnlyCollection<string> Errors)
{
    public static RegistrationResult Success(string userId) => new(true, userId, Array.Empty<string>());

    public static RegistrationResult Failure(IEnumerable<string> errors) => new(false, null, errors.ToArray());
}
