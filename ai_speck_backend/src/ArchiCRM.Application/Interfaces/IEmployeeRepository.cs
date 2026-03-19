using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<PagedResponse<EmployeeListDto>> GetList(EmployeeFilterDto filter, int tenantId);
    Task<EmployeeDetailDto?> GetById(int id, int tenantId);
    Task<int> Create(EmployeeCreateDto dto, int companyId, int tenantId, int userId);
    Task Update(int id, EmployeeUpdateDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
    Task<List<EmployeeLookupDto>> GetLookup(string? search, bool onlyUnlinked, int tenantId);
    Task SaveSpecializations(int employeeId, List<SpecializationCreateDto> specs, int tenantId);
    Task ClearHeadEmployee(int employeeId, int tenantId);
    Task ClearUserAccount(int employeeId, int tenantId);
}
