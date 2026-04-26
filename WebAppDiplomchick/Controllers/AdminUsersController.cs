using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppDiplomchick.Data;
using WebAppDiplomchick.DTOs;
using WebAppDiplomchick.Services;

namespace WebAppDiplomchick.Controllers;

[Authorize(Policy = "CanViewAudit")]
[ApiController]
[Route("api/admin/users")]
public class AdminUsersController : ControllerBase
{
    private static readonly string[] AllowedRoles = ["Admin", "Viewer"];
    private readonly AppDbContext _context;
    private readonly IEventLogService _eventLog;

    public AdminUsersController(AppDbContext context, IEventLogService eventLog)
    {
        _context = context;
        _eventLog = eventLog;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .OrderBy(x => x.Login)
            .Select(x => new AdminUserReadDto
            {
                Id = x.Id,
                Login = x.Login,
                Role = x.Role
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateUserRoleDto dto)
    {
        if (!AllowedRoles.Contains(dto.Role))
            return BadRequest(new { message = "Allowed roles: Admin, Viewer." });

        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user == null)
            return NotFound(new { message = "User not found." });

        if (user.Role == dto.Role)
            return Ok(new { message = "Role is already set.", user.Id, user.Role });

        var oldRole = user.Role;
        user.Role = dto.Role;
        await _context.SaveChangesAsync();
        await _eventLog.LogAsync(HttpContext, "RoleChange", "User", user.Id.ToString(), $"Changed role {oldRole} -> {dto.Role}");

        return Ok(new { message = "Role updated.", user.Id, user.Role });
    }
}
