using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;

namespace ArchiCRM.Application.Interfaces;

public interface ICptyPersonService
{
    Task<PagedResponse<CptyPersonListDto>> GetList(CptyPersonFilterDto filter);
    Task<CptyPersonDetailDto> GetById(int id);
    Task<CptyPersonDetailDto> Create(CptyPersonCreateDto dto, int userId);
    Task<CptyPersonDetailDto> Update(int id, CptyPersonCreateDto dto, int userId);
    Task Delete(int id);
}
