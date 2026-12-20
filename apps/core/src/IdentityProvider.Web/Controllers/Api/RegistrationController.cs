using IdentityProvider.Application.Abstractions;
using IdentityProvider.Web.Contracts.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityProvider.Web.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/account")]
public sealed class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost("register")]
    [ProducesResponseType<RegisterResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registrationService.RegisterAsync(request.ToApplicationRequest(), cancellationToken);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(error => error.Contains("already exists", StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Registration failed",
                    Detail = "An account with this email already exists.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["registration"] = result.Errors.ToArray()
            })
            {
                Title = "Registration failed",
                Status = StatusCodes.Status400BadRequest
            });
        }

        return StatusCode(StatusCodes.Status201Created, new RegisterResponse(result.UserId!));
    }
}
