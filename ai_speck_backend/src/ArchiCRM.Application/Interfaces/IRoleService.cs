using ArchiCRM.Application.DTOs.Auth;

namespace ArchiCRM.Application.Interfaces;

public interface IRoleService
{
    Task<List<RoleDto>> GetAll();
    Task<RoleDto> GetById(int id);
    Task<List<PermissionDto>> GetAllPermissions();
    Task UpdatePermissions(int roleId, int[] permissionIds);
}
