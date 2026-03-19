using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Application.Interfaces;

public interface IRoleRepository
{
    Task<List<Role>> GetAll(int tenantId);
    Task<Role?> GetById(int id, int tenantId);
    Task<List<Permission>> GetAllPermissions();
    Task SetPermissions(int roleId, int[] permissionIds, int tenantId);
}
