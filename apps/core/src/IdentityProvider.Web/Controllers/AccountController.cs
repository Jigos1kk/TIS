using System.Security.Claims;
using Duende.IdentityServer.Services;
using IdentityProvider.Application.Abstractions;
using IdentityProvider.Application.DTOs;
using IdentityProvider.Web.Models.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityProvider.Web.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly IRegistrationService _registrationService;
    private readonly IAuthenticationService _authenticationService;
    private readonly IAccountService _accountService;
    private readonly IIdentityServerInteractionService _interactionService;

    public AccountController(
        IRegistrationService registrationService,
        IAuthenticationService authenticationService,
        IAccountService accountService,
        IIdentityServerInteractionService interactionService)
    {
        _registrationService = registrationService;
        _authenticationService = authenticationService;
        _accountService = accountService;
        _interactionService = interactionService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new RegistrationRequest(
            model.Email,
            model.Password,
            model.UserName,
            model.FirstName,
            model.LastName);

        var result = await _registrationService.RegisterAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        var loginResult = await _authenticationService.PasswordSignInAsync(
            new LoginRequest(model.Email, model.Password, RememberMe: false),
            cancellationToken);

        if (loginResult.Succeeded)
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        TempData["SuccessMessage"] = "Регистрация прошла успешно. Пожалуйста, выполните вход.";
        return RedirectToAction(nameof(Login), new { returnUrl = model.ReturnUrl });
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authenticationService.PasswordSignInAsync(
            new LoginRequest(model.Email, model.Password, model.RememberMe),
            cancellationToken);

        if (result.Succeeded)
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        await _authenticationService.SignOutAsync(cancellationToken);
        return RedirectToLocal(returnUrl);
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var result = await _accountService.ChangePasswordAsync(
            new ChangePasswordRequest(userId, model.CurrentPassword, model.NewPassword),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["SuccessMessage"] = "Пароль успешно изменён.";
        return RedirectToAction(nameof(ChangePassword));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl))
        {
            if (Url.IsLocalUrl(returnUrl) || _interactionService.IsValidReturnUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
        }

        return RedirectToAction("Index", "Home");
    }
}
