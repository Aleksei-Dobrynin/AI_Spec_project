using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;

namespace ArchiCRM.Application.Interfaces;

public interface ICptyOrganizationService
{
    Task<PagedResponse<CptyOrgListDto>> GetList(CptyOrgFilterDto filter);
    Task<CptyOrgDetailDto> GetById(int id);
    Task<CptyOrgDetailDto> Create(CptyOrgCreateDto dto, int userId);
    Task<CptyOrgDetailDto> Update(int id, CptyOrgUpdateDto dto, int userId);
    Task Delete(int id);
}
