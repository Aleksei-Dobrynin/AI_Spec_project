using ArchiCRM.API.Filters;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/refs")]
[Authorize]
public class ReferencesController : ControllerBase
{
    private readonly IReferenceService _refService;

    public ReferencesController(IReferenceService refService) => _refService = refService;

    [HttpGet("{tableName}")]
    public async Task<IActionResult> GetAll(string tableName)
    {
        return Ok(await _refService.GetAll(tableName));
    }

    [HttpPost("{tableName}")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> Create(string tableName, [FromBody] Dictionary<string, object?> data)
    {
        var id = await _refService.Create(tableName, data);
        return Created($"/api/refs/{tableName}/{id}", new { id });
    }

    [HttpPut("{tableName}/{id:int}")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> Update(string tableName, int id, [FromBody] Dictionary<string, object?> data)
    {
        await _refService.Update(tableName, id, data);
        return Ok();
    }

    [HttpDelete("{tableName}/{id:int}")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> Delete(string tableName, int id)
    {
        await _refService.Delete(tableName, id);
        return NoContent();
    }
}
