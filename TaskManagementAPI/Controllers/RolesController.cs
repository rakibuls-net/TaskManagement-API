using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly AppDbContext _context;

    public RolesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Roles
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _context.Roles
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name
            })
            .ToListAsync();

        return Ok(roles);
    }

    // GET: api/Roles/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var role = await _context.Roles.FindAsync(id);

        if (role == null)
            return NotFound(new { message = "Role not found" });

        return Ok(new RoleDto
        {
            Id = role.Id,
            Name = role.Name
        });
    }

    // POST: api/Roles
    [HttpPost]
    public async Task<IActionResult> Create(RoleDto dto)
    {
        if (await _context.Roles.AnyAsync(r => r.Name == dto.Name))
            return BadRequest(new { message = "Role already exists" });

        var role = new Role { Name = dto.Name };
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = role.Id }, new RoleDto
        {
            Id = role.Id,
            Name = role.Name
        });
    }

    // PUT: api/Roles/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, RoleDto dto)
    {
        var role = await _context.Roles.FindAsync(id);

        if (role == null)
            return NotFound(new { message = "Role not found" });

        // Check if the new name already exists (excluding current role)
        if (await _context.Roles.AnyAsync(r => r.Name == dto.Name && r.Id != id))
            return BadRequest(new { message = "Role name already exists" });

        role.Name = dto.Name;
        await _context.SaveChangesAsync();

        return Ok(new RoleDto
        {
            Id = role.Id,
            Name = role.Name
        });
    }

    // DELETE: api/Roles/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _context.Roles.FindAsync(id);

        if (role == null)
            return NotFound(new { message = "Role not found" });

        // Safety check: Don't allow deleting roles that are in use
        var usersWithRole = await _context.Users.CountAsync(u => u.RoleId == id);
        if (usersWithRole > 0)
            return BadRequest(new { message = $"Cannot delete role. {usersWithRole} user(s) are assigned to this role." });

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}