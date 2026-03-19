using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class RoleService : IRoleService
{
    private const int TenantId = 1;

    private readonly IRoleRepository _roleRepo;

    public RoleService(IRoleRepository roleRepo)
    {
        _roleRepo = roleRepo;
    }

    public async Task<List<RoleDto>> GetAll()
    {
        var roles = await _roleRepo.GetAll(TenantId);
        return roles.Select(r => new RoleDto
        {
            Id = r.Id,
            Name = r.Code,
            Label = r.Name,
            Color = r.Color,
            IsSystem = r.IsSystem,
            Permissions = r.Permissions.Select(p => p.Code).ToArray()
        }).ToList();
    }

    public async Task<RoleDto> GetById(int id)
    {
        var role = await _roleRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Роль", id);

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Code,
            Label = role.Name,
            Color = role.Color,
            IsSystem = role.IsSystem,
            Permissions = role.Permissions.Select(p => p.Code).ToArray()
        };
    }

    public async Task<List<PermissionDto>> GetAllPermissions()
    {
        var permissions = await _roleRepo.GetAllPermissions();
        return permissions.Select(p => new PermissionDto
        {
            Id = p.Id,
            Code = p.Code,
            Resource = p.Resource,
            Action = p.Action,
            Description = p.Description
        }).ToList();
    }

    public async Task UpdatePermissions(int roleId, int[] permissionIds)
    {
        _ = await _roleRepo.GetById(roleId, TenantId)
            ?? throw new EntityNotFoundException("Роль", roleId);

        await _roleRepo.SetPermissions(roleId, permissionIds, TenantId);
    }
}
