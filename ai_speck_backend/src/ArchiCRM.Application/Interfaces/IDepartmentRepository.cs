using ArchiCRM.Application.DTOs.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface IDepartmentRepository
{
    Task<List<DepartmentNodeDto>> GetTree(int tenantId);
    Task<List<DepartmentFlatDto>> GetFlatList(int tenantId);
    Task<DepartmentFlatDto?> GetById(int id, int tenantId);
    Task<int> Create(DepartmentCreateDto dto, int companyId, int tenantId, int userId);
    Task Update(int id, DepartmentUpdateDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
    Task<bool> HasChildren(int id, int tenantId);
    Task<bool> HasEmployees(int id, int tenantId);
    Task<bool> NameExists(string name, int? parentId, int tenantId, int? excludeId = null);
    Task<bool> CodeExists(string code, int tenantId, int? excludeId = null);
}
