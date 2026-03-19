using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/templates")]
[Authorize]
[RequirePermission("templates.read")]
public class TemplatesController : ControllerBase
{
    private const int TenantId = 1;
    private readonly ITemplateService _templateService;

    public TemplatesController(ITemplateService templateService) => _templateService = templateService;

    [HttpGet]
    public async Task<ActionResult<PagedResponse<TemplateListDto>>> GetList([FromQuery] TemplateFilterDto filter)
    {
        return Ok(await _templateService.GetList(filter, TenantId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TemplateDetailDto>> GetById(int id)
    {
        return Ok(await _templateService.GetById(id, TenantId));
    }

    [HttpPost]
    [RequirePermission("templates.create")]
    public async Task<ActionResult<TemplateDetailDto>> Create([FromBody] TemplateSaveDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var template = await _templateService.Create(dto, TenantId, userId);
        return CreatedAtAction(nameof(GetById), new { id = template.Id }, template);
    }

    [HttpPut("{id:int}")]
    [RequirePermission("templates.update")]
    public async Task<ActionResult<TemplateDetailDto>> Update(int id, [FromBody] TemplateSaveDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _templateService.Update(id, dto, TenantId, userId));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("templates.delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await _templateService.Delete(id, TenantId);
        return NoContent();
    }
}
