using ArchiCRM.Application.DTOs.Profile;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService) => _profileService = profileService;

    [HttpGet]
    public async Task<ActionResult<EmployeeProfileDto>> GetProfile()
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _profileService.GetProfile(userId));
    }

    [HttpPut]
    public async Task<ActionResult<EmployeeProfileDto>> UpdateProfile([FromBody] ProfileUpdateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _profileService.UpdateProfile(userId, dto));
    }

    [HttpPost("avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(new { code = "FILE_TOO_LARGE", message = "Максимальный размер файла 5 МБ" });

        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var url = await _profileService.UploadAvatar(userId, file.OpenReadStream(), file.FileName);
        return Ok(new { avatarUrl = url });
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        await _profileService.ChangePassword(userId, dto);
        return NoContent();
    }
}
