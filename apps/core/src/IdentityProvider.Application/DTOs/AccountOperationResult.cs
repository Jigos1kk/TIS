namespace IdentityProvider.Application.DTOs;

public sealed record AccountOperationResult(
    bool Succeeded,
    IReadOnlyCollection<string> Errors)
{
    public static AccountOperationResult Success() => new(true, Array.Empty<string>());

    public static AccountOperationResult Failure(IEnumerable<string> errors) => new(false, errors.ToArray());
}
