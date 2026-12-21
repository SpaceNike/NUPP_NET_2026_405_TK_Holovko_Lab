using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ParcelPoint.Infrastructure.Models;
using ParcelPoint.REST.Models;

namespace ParcelPoint.REST.Controllers;

[ApiController]
[Route("api/account")]
[Produces("application/json")]
public class AccountController : ControllerBase
{
    private readonly UserManager<UserModel> _users;
    private readonly RoleManager<IdentityRole> _roles;

    public AccountController(UserManager<UserModel> users, RoleManager<IdentityRole> roles)
    {
        _users = users;
        _roles = roles;
    }

    /// <summary>Дані поточного користувача з токена.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(MeModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MeModel>> Me()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Unauthorized();
        return Ok(new MeModel
        {
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = await _users.GetRolesAsync(user),
            CustomerId = user.CustomerId
        });
    }

    /// <summary>Список ролей системи.</summary>
    [HttpGet("roles")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetRoles() => Ok(_roles.Roles.Select(r => r.Name).ToList());

    /// <summary>Призначення ролі користувачу (лише адміністратор).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPost("roles")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRole(AssignRoleModel model)
    {
        if (!Roles.All.Contains(model.Role)) return BadRequest(new { error = $"Ролі {model.Role} не існує" });
        var user = await _users.FindByEmailAsync(model.Email);
        if (user == null) return NotFound(new { error = $"Користувача {model.Email} не знайдено" });
        if (!await _users.IsInRoleAsync(user, model.Role)) await _users.AddToRoleAsync(user, model.Role);
        return NoContent();
    }

    /// <summary>Прив'язка облікового запису до клієнта (оператор або адміністратор).</summary>
    [Authorize(Roles = $"{Roles.Admin},{Roles.Operator}")]
    [HttpPost("link-customer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LinkCustomer(LinkCustomerModel model)
    {
        var user = await _users.FindByEmailAsync(model.Email);
        if (user == null) return NotFound(new { error = $"Користувача {model.Email} не знайдено" });
        user.CustomerId = model.CustomerId;
        await _users.UpdateAsync(user);
        if (!await _users.IsInRoleAsync(user, Roles.Customer)) await _users.AddToRoleAsync(user, Roles.Customer);
        return NoContent();
    }
}
