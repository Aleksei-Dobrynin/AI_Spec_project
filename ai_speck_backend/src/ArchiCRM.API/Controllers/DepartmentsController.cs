using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private const int TenantId = 1;
    private readonly IDepartmentService _deptService;

    public DepartmentsController(IDepartmentService deptService) => _deptService = deptService;

    [HttpGet("tree")]
    [RequirePermission("employees.read")]
    public async Task<ActionResult<List<DepartmentNodeDto>>> GetTree()
    {
        return Ok(await _deptService.GetTree(TenantId));
    }

    [HttpGet]
    public async Task<ActionResult<List<DepartmentFlatDto>>> GetFlatList()
    {
        return Ok(await _deptService.GetFlatList(TenantId));
    }

    [HttpPost]
    [RequirePermission("employees.create")]
    public async Task<ActionResult<DepartmentFlatDto>> Create([FromBody] DepartmentCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var dept = await _deptService.Create(dto, TenantId, userId);
        return CreatedAtAction(nameof(GetFlatList), null, dept);
    }

    [HttpPut("{id:int}")]
    [RequirePermission("employees.update")]
    public async Task<ActionResult<DepartmentFlatDto>> Update(int id, [FromBody] DepartmentUpdateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _deptService.Update(id, dto, TenantId, userId));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("employees.delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await _deptService.Delete(id, TenantId);
        return NoContent();
    }
}
