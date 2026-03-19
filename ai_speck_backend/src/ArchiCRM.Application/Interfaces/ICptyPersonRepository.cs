using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;

namespace ArchiCRM.Application.Interfaces;

public interface ICptyPersonRepository
{
    Task<PagedResponse<CptyPersonListDto>> GetList(CptyPersonFilterDto filter, int tenantId);
    Task<CptyPersonDetailDto?> GetById(int id, int tenantId);
    Task<int> Create(CptyPersonCreateDto dto, int tenantId, int userId);
    Task Update(int id, CptyPersonCreateDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
}
