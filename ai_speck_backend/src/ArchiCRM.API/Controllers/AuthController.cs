using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.Login(dto);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<RefreshResponse>> Refresh([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.Refresh(dto.RefreshToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        await _authService.Logout(userId);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDetailDto>> Me()
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var user = await _authService.GetCurrentUser(userId);
        return Ok(user);
    }
}
