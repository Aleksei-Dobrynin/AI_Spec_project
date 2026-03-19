using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResponse<EmployeeListDto>> GetList(EmployeeFilterDto filter, int tenantId);
    Task<EmployeeDetailDto> GetById(int id, int tenantId);
    Task<EmployeeDetailDto> Create(EmployeeCreateDto dto, int tenantId, int userId);
    Task<EmployeeDetailDto> Update(int id, EmployeeUpdateDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
    Task<List<EmployeeLookupDto>> GetLookup(string? search, bool onlyUnlinked, int tenantId);
}
