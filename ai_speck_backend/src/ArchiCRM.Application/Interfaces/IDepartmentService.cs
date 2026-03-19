using ArchiCRM.Application.DTOs.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentNodeDto>> GetTree(int tenantId);
    Task<List<DepartmentFlatDto>> GetFlatList(int tenantId);
    Task<DepartmentFlatDto> Create(DepartmentCreateDto dto, int tenantId, int userId);
    Task<DepartmentFlatDto> Update(int id, DepartmentUpdateDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
}
