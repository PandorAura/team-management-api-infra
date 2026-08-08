using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamManagerAPI.Data;
using TeamManagerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using TeamManagerAPI.dtos;
using System.Security.Claims;

namespace TeamManagerAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjectsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetProjects()
    {
        var userId = GetUserId();

        var projects = await _context.Projects
            .Where(p => p.CreatedById == userId)
            .ToListAsync();

        return Ok(projects);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(Project project)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        project.CreatedById = userId;

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return Ok(project);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, Project updatedProject)
    {
        var userId = GetUserId();

        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        if (project.CreatedById != userId)
            return Forbid(); // 🔥 important

        project.Name = updatedProject.Name;
        project.Description = updatedProject.Description;

        await _context.SaveChangesAsync();

        return Ok(project);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        if (project.CreatedById != userId)
            return Forbid();

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return Ok();
    }

    private string? GetUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}