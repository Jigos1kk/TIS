using IdentityProvider.Application.Abstractions;
using IdentityProvider.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace IdentityProvider.Infrastructure.Identity;

public sealed class AccountService : IAccountService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        UserManager<AppUser> userManager,
        ILogger<AccountService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<AppUserDto?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(email.Trim());
        return user is null
            ? null
            : new AppUserDto(user.Id, user.Email!, user.UserName!);
    }

    public async Task<AccountOperationResult> ChangePasswordAsync(
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            return AccountOperationResult.Failure(["The user account was not found."]);
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description).ToArray();
            _logger.LogWarning("Failed to change password for user {UserId}: {Errors}",
                user.Id,
                string.Join("; ", errors));
            return AccountOperationResult.Failure(errors);
        }

        _logger.LogInformation("Password changed for user {UserId}", user.Id);
        return AccountOperationResult.Success();
    }
}
