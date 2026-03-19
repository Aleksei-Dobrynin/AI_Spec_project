using ArchiCRM.API.Filters;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiCRM.API.Controllers;

[ApiController]
[Route("api/company")]
[Authorize]
public class CompanyController : ControllerBase
{
    private const int TenantId = 1;
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService) => _companyService = companyService;

    [HttpGet]
    [RequirePermission("employees.read")]
    public async Task<ActionResult<CompanyDetailDto>> Get()
    {
        return Ok(await _companyService.Get(TenantId));
    }

    [HttpPut]
    [RequirePermission("employees.update")]
    public async Task<ActionResult<CompanyDetailDto>> Update([FromBody] CompanyUpdateDto dto)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _companyService.Update(dto, TenantId, userId));
    }

    [HttpPost("logo")]
    [RequirePermission("employees.update")]
    public async Task<IActionResult> UploadLogo(IFormFile file)
    {
        if (file.Length > 2 * 1024 * 1024)
            return BadRequest(new { code = "FILE_TOO_LARGE", message = "Максимальный размер файла 2 МБ" });

        var allowed = new[] { "image/jpeg", "image/png", "image/svg+xml" };
        if (!allowed.Contains(file.ContentType))
            return BadRequest(new { code = "INVALID_FILE_TYPE", message = "Допустимые форматы: JPEG, PNG, SVG" });

        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var logoUrl = await _companyService.UploadLogo(file.OpenReadStream(), file.FileName, file.ContentType, TenantId, userId);
        return Ok(new { logoUrl });
    }
}
