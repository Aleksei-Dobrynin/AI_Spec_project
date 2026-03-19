using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService) => _roleService = roleService;

    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAll()
    {
        return Ok(await _roleService.GetAll());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoleDto>> GetById(int id)
    {
        return Ok(await _roleService.GetById(id));
    }

    [HttpGet("permissions")]
    public async Task<ActionResult<List<PermissionDto>>> GetAllPermissions()
    {
        return Ok(await _roleService.GetAllPermissions());
    }

    [HttpPut("{id:int}/permissions")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> UpdatePermissions(int id, [FromBody] RolePermissionsUpdateDto dto)
    {
        await _roleService.UpdatePermissions(id, dto.PermissionIds);
        return Ok(await _roleService.GetById(id));
    }
}
