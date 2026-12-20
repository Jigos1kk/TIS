using System.ComponentModel.DataAnnotations;
using IdentityProvider.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityProvider.Web.Controllers.Api;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/roles")]
public sealed class RoleAdminController : ControllerBase
{
    private readonly IRoleManagementService _roleService;

    public RoleAdminController(IRoleManagementService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public Task<IReadOnlyCollection<string>> GetRoles(CancellationToken cancellationToken) =>
        _roleService.GetRolesAsync(cancellationToken);

    [HttpPost]
    public async Task<IActionResult> CreateRole(CreateRoleRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var result = await _roleService.CreateRoleAsync(request.Name, cancellationToken);
        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created)
            : Conflict(new { errors = result.Errors });
    }

    [HttpPut("assign")]
    public async Task<IActionResult> AssignRole(AssignRoleRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var result = await _roleService.AssignRoleAsync(request.Email, request.RoleName, cancellationToken);
        return result.Succeeded ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    [HttpGet("user")]
    public async Task<IActionResult> GetUserRoles([FromQuery] string email, CancellationToken cancellationToken)
    {
        var roles = await _roleService.GetUserRolesAsync(email, cancellationToken);
        return Ok(roles);
    }
}

public sealed class CreateRoleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
}

public sealed class AssignRoleRequest
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100)] public string RoleName { get; set; } = string.Empty;
}
