using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SohoTavern.Api.Models;
using SohoTavern.Api.Services;

namespace SohoTavern.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ChecklistController : ControllerBase
{
    private readonly ChecklistService _service;

    public ChecklistController(ChecklistService service) => _service = service;

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private UserRole CurrentRole => Enum.Parse<UserRole>(User.FindFirstValue(ClaimTypes.Role)!, ignoreCase: true);
    private string CurrentName => User.FindFirstValue(ClaimTypes.Name)!;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var checklists = await _service.GetAllAsync(CurrentUserId, CurrentRole);
        return Ok(new { status = "success", data = checklists });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var checklist = await _service.GetByIdAsync(id);
        return Ok(new { status = "success", data = checklist });
    }

    [HttpPost]
    [Authorize(Policy = "CuratorOnly")]
    public async Task<IActionResult> Create([FromBody] CreateChecklistDto dto)
    {
        var checklist = await _service.CreateAsync(dto, CurrentUserId, CurrentName);
        return StatusCode(201, new { status = "success", data = checklist });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateChecklistDto dto)
    {
        var checklist = await _service.UpdateAsync(id, CurrentUserId, CurrentRole, dto);
        return Ok(new { status = "success", data = checklist });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id, CurrentUserId, CurrentRole);
        return NoContent();
    }
}