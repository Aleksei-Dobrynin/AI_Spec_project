using ArchiCRM.Application.DTOs.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface ICompanyRepository
{
    Task<CompanyDetailDto?> GetByTenant(int tenantId);
    Task Update(CompanyUpdateDto dto, int companyId, int tenantId, int userId);
    Task UpdateBankAccounts(List<BankAccountUpdateDto> accounts, int companyId, int tenantId);
    Task UpdateLogo(int companyId, string logoPath, int tenantId);
}
