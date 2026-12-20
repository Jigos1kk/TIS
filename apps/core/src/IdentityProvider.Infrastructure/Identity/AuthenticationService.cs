using IdentityProvider.Application.Abstractions;
using IdentityProvider.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.Identity;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        SignInManager<AppUser> signInManager,
        ILogger<AuthenticationService> logger)
    {
        _signInManager = signInManager;
        _logger = logger;
    }

    public async Task<AuthenticationResult> PasswordSignInAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _signInManager.PasswordSignInAsync(
            request.Email.Trim(),
            request.Password,
            request.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            _logger.LogInformation("User {Email} signed in successfully", request.Email);
            return AuthenticationResult.Success();
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("User {Email} is locked out", request.Email);
            return AuthenticationResult.Failure(["The account is temporarily locked. Try again later."], isLockedOut: true);
        }

        if (result.RequiresTwoFactor)
        {
            return AuthenticationResult.Failure(["Two-factor authentication is required."], requiresTwoFactor: true);
        }

        _logger.LogWarning("Failed sign-in attempt for {Email}", request.Email);
        return AuthenticationResult.Failure(["Invalid email or password."]);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _signInManager.SignOutAsync();
    }
}
