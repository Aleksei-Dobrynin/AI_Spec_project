using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/audit")]
[Authorize]
[RequirePermission("users.read")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService) => _auditService = auditService;

    [HttpGet]
    public async Task<ActionResult<PagedResponse<AuditEntryDto>>> GetList([FromQuery] AuditFilterDto filter)
    {
        return Ok(await _auditService.GetList(filter));
    }
}
