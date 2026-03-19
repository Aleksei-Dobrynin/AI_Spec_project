using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class CompanyService : ICompanyService
{
    private const int TenantId = 1;

    private readonly ICompanyRepository _companyRepo;
    private readonly IFileStorageService _fileStorage;

    public CompanyService(ICompanyRepository companyRepo, IFileStorageService fileStorage)
    {
        _companyRepo = companyRepo;
        _fileStorage = fileStorage;
    }

    public async Task<CompanyDetailDto> Get(int tenantId)
    {
        return await _companyRepo.GetByTenant(TenantId)
            ?? throw new EntityNotFoundException("Компания", "tenant=" + TenantId);
    }

    public async Task<CompanyDetailDto> Update(CompanyUpdateDto dto, int tenantId, int userId)
    {
        var company = await _companyRepo.GetByTenant(TenantId)
            ?? throw new EntityNotFoundException("Компания", "tenant=" + TenantId);

        await _companyRepo.Update(dto, company.Id, TenantId, userId);
        await _companyRepo.UpdateBankAccounts(dto.BankAccounts, company.Id, TenantId);

        return await Get(TenantId);
    }

    public async Task<string> UploadLogo(Stream fileStream, string fileName, string contentType, int tenantId, int userId)
    {
        var company = await _companyRepo.GetByTenant(TenantId)
            ?? throw new EntityNotFoundException("Компания", "tenant=" + TenantId);

        var path = await _fileStorage.SaveFile(fileStream, fileName, "company");
        await _companyRepo.UpdateLogo(company.Id, path, TenantId);
        return path;
    }
}
