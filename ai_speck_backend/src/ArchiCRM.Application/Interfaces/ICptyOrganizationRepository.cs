using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;

namespace ArchiCRM.Application.Interfaces;

public interface ICptyOrganizationRepository
{
    Task<PagedResponse<CptyOrgListDto>> GetList(CptyOrgFilterDto filter, int tenantId);
    Task<CptyOrgDetailDto?> GetById(int id, int tenantId);
    Task<bool> ExistsByInn(string inn, int tenantId, int? excludeId = null);
    Task<int> Create(CptyOrgCreateDto dto, int tenantId, int userId);
    Task Update(int id, CptyOrgUpdateDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
    Task<List<CptyBankAccountDto>> GetBankAccounts(int organizationId, int tenantId);
    Task SaveBankAccounts(int organizationId, List<CptyBankAccountSaveDto> bankAccounts, int tenantId, int userId);
}
