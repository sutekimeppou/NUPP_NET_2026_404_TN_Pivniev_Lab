using Library.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.REST.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/users")]
public class UsersController(UserManager<AppUser> users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = new List<object>();
        foreach (AppUser user in await users.Users.ToListAsync())
        {
            result.Add(new { user.Id, user.Email, Roles = await users.GetRolesAsync(user) });
        }
        return Ok(result);
    }

    [HttpPut("{id}/role")]
    public async Task<IActionResult> SetRole(string id, RoleRequest request)
    {
        AppUser? user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        IList<string> previous = await users.GetRolesAsync(user);
        IdentityResult removed = await users.RemoveFromRolesAsync(user, previous);
        if (!removed.Succeeded) return BadRequest(removed.Errors);
        IdentityResult added = await users.AddToRoleAsync(user, request.Role);
        return added.Succeeded ? NoContent() : BadRequest(added.Errors);
    }
}
