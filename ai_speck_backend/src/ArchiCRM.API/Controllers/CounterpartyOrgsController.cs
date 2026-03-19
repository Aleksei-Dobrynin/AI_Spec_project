using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/counterparties/orgs")]
[Authorize]
[RequirePermission("counterparties.read")]
public class CounterpartyOrgsController : ControllerBase
{
    private readonly ICptyOrganizationService _orgService;

    public CounterpartyOrgsController(ICptyOrganizationService orgService) => _orgService = orgService;

    [HttpGet]
    public async Task<ActionResult<PagedResponse<CptyOrgListDto>>> GetList([FromQuery] CptyOrgFilterDto filter)
    {
        return Ok(await _orgService.GetList(filter));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CptyOrgDetailDto>> GetById(int id)
    {
        return Ok(await _orgService.GetById(id));
    }

    [HttpPost]
    [RequirePermission("counterparties.create")]
    public async Task<ActionResult<CptyOrgDetailDto>> Create([FromBody] CptyOrgCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var org = await _orgService.Create(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = org.Id }, org);
    }

    [HttpPut("{id:int}")]
    [RequirePermission("counterparties.update")]
    public async Task<ActionResult<CptyOrgDetailDto>> Update(int id, [FromBody] CptyOrgUpdateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _orgService.Update(id, dto, userId));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("counterparties.delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await _orgService.Delete(id);
        return NoContent();
    }
}
