using System.ComponentModel.DataAnnotations;
using IdentityProvider.Application.DTOs;

namespace IdentityProvider.Web.Contracts.Account;

public sealed class RegisterRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [StringLength(256)]
    public string? UserName { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public RegistrationRequest ToApplicationRequest() => new(Email, Password, UserName, FirstName, LastName);
}

public sealed record RegisterResponse(string UserId);
