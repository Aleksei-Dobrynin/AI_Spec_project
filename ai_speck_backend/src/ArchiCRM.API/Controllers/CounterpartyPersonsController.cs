using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/counterparties/persons")]
[Authorize]
[RequirePermission("counterparties.read")]
public class CounterpartyPersonsController : ControllerBase
{
    private readonly ICptyPersonService _personService;

    public CounterpartyPersonsController(ICptyPersonService personService) => _personService = personService;

    [HttpGet]
    public async Task<ActionResult<PagedResponse<CptyPersonListDto>>> GetList([FromQuery] CptyPersonFilterDto filter)
    {
        return Ok(await _personService.GetList(filter));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CptyPersonDetailDto>> GetById(int id)
    {
        return Ok(await _personService.GetById(id));
    }

    [HttpPost]
    [RequirePermission("counterparties.create")]
    public async Task<ActionResult<CptyPersonDetailDto>> Create([FromBody] CptyPersonCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var person = await _personService.Create(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = person.Id }, person);
    }

    [HttpPut("{id:int}")]
    [RequirePermission("counterparties.update")]
    public async Task<ActionResult<CptyPersonDetailDto>> Update(int id, [FromBody] CptyPersonCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _personService.Update(id, dto, userId));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("counterparties.delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await _personService.Delete(id);
        return NoContent();
    }
}
