using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
[RequirePermission("employees.read")]
public class EmployeesController : ControllerBase
{
    private const int TenantId = 1;
    private readonly IEmployeeService _empService;

    public EmployeesController(IEmployeeService empService) => _empService = empService;

    [HttpGet]
    public async Task<ActionResult<PagedResponse<EmployeeListDto>>> GetList([FromQuery] EmployeeFilterDto filter)
    {
        return Ok(await _empService.GetList(filter, TenantId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDetailDto>> GetById(int id)
    {
        return Ok(await _empService.GetById(id, TenantId));
    }

    [HttpPost]
    [RequirePermission("employees.create")]
    public async Task<ActionResult<EmployeeDetailDto>> Create([FromBody] EmployeeCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var employee = await _empService.Create(dto, TenantId, userId);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:int}")]
    [RequirePermission("employees.update")]
    public async Task<ActionResult<EmployeeDetailDto>> Update(int id, [FromBody] EmployeeUpdateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _empService.Update(id, dto, TenantId, userId));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("employees.delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await _empService.Delete(id, TenantId);
        return NoContent();
    }

    [HttpGet("lookup")]
    [RequirePermission("employees.read")]
    public async Task<ActionResult<List<EmployeeLookupDto>>> Lookup([FromQuery] string? search, [FromQuery] bool onlyUnlinked = false)
    {
        return Ok(await _empService.GetLookup(search, onlyUnlinked, TenantId));
    }
}
