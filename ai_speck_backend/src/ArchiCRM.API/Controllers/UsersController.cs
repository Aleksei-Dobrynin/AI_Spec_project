using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
[RequirePermission("users.read")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet]
    public async Task<ActionResult<PagedResponse<UserListDto>>> GetList([FromQuery] PagedRequest request)
    {
        return Ok(await _userService.GetList(request));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDetailDto>> GetById(int id)
    {
        return Ok(await _userService.GetById(id));
    }

    [HttpGet("check-login")]
    public async Task<ActionResult<object>> CheckLogin([FromQuery] string login, [FromQuery] int? excludeUserId)
    {
        var exists = await _userService.CheckLoginExists(login, excludeUserId);
        return Ok(new { exists });
    }

    [HttpPost]
    [RequirePermission("users.create")]
    public async Task<ActionResult<UserDetailDto>> Create([FromBody] UserCreateDto dto)
    {
        var user = await _userService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}")]
    [RequirePermission("users.update")]
    public async Task<ActionResult<UserDetailDto>> Update(int id, [FromBody] UserUpdateDto dto)
    {
        return Ok(await _userService.Update(id, dto));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("users.delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.Delete(id);
        return NoContent();
    }
}
