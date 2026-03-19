using ArchiCRM.Application.DTOs.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface ICompanyService
{
    Task<CompanyDetailDto> Get(int tenantId);
    Task<CompanyDetailDto> Update(CompanyUpdateDto dto, int tenantId, int userId);
    Task<string> UploadLogo(Stream fileStream, string fileName, string contentType, int tenantId, int userId);
}
