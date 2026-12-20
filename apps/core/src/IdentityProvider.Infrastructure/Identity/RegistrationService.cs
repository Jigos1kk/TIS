using System.Security.Claims;
using IdentityProvider.Application.Abstractions;
using IdentityProvider.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.Identity;

public sealed class RegistrationService : IRegistrationService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ILogger<RegistrationService> _logger;

    public RegistrationService(
        UserManager<AppUser> userManager,
        ILogger<RegistrationService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<RegistrationResult> RegisterAsync(
        RegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var email = request.Email.Trim();
        var userName = string.IsNullOrWhiteSpace(request.UserName)
            ? email
            : request.UserName.Trim();

        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            _logger.LogWarning("Registration failed: user with email {Email} already exists", email);
            return RegistrationResult.Failure(["User with this email already exists."]);
        }

        var user = new AppUser
        {
            UserName = userName,
            Email = email,
            FirstName = request.FirstName?.Trim(),
            LastName = request.LastName?.Trim()
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToArray();
            _logger.LogWarning("Failed to register user {Email}: {Errors}", email, string.Join("; ", errors));
            return RegistrationResult.Failure(errors);
        }

        var claims = new List<Claim>
        {
            new("email", email),
            new("name", userName)
        };

        if (!string.IsNullOrWhiteSpace(user.FirstName))
        {
            claims.Add(new Claim("given_name", user.FirstName));
        }

        if (!string.IsNullOrWhiteSpace(user.LastName))
        {
            claims.Add(new Claim("family_name", user.LastName));
        }

        var claimResult = await _userManager.AddClaimsAsync(user, claims);
        if (!claimResult.Succeeded)
        {
            _logger.LogWarning("User {UserId} was created, but failed to add claims: {Errors}",
                user.Id,
                string.Join("; ", claimResult.Errors.Select(e => e.Description)));
        }

        _logger.LogInformation("User {UserId} registered successfully", user.Id);
        return RegistrationResult.Success(user.Id);
    }
}
