using Dapper;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly IDapperContext _db;

    public RoleRepository(IDapperContext db) => _db = db;

    public async Task<List<Role>> GetAll(int tenantId)
    {
        using var conn = _db.CreateConnection();
        var roleDict = new Dictionary<int, Role>();

        await conn.QueryAsync<Role, Permission, Role>(
            @"SELECT r.id, r.tenant_id AS TenantId, r.name, r.code, r.description, r.color,
                     r.is_system AS IsSystem, r.is_active AS IsActive,
                     r.created_at AS CreatedAt, r.updated_at AS UpdatedAt,
                     p.id, p.name, p.code, p.resource, p.action, p.description,
                     p.created_at AS CreatedAt, p.updated_at AS UpdatedAt
              FROM auth_role r
              LEFT JOIN auth_role_permission rp ON rp.role_id = r.id AND rp.tenant_id = r.tenant_id
              LEFT JOIN auth_permission p ON p.id = rp.permission_id
              WHERE r.tenant_id = @TenantId AND r.is_active = true
              ORDER BY r.id",
            (role, permission) =>
            {
                if (!roleDict.TryGetValue(role.Id, out var existingRole))
                {
                    existingRole = role;
                    existingRole.Permissions = new List<Permission>();
                    roleDict[role.Id] = existingRole;
                }
                if (permission != null && permission.Id > 0)
                    existingRole.Permissions.Add(permission);
                return existingRole;
            },
            new { TenantId = tenantId },
            splitOn: "id");

        return roleDict.Values.ToList();
    }

    public async Task<Role?> GetById(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var roleDict = new Dictionary<int, Role>();

        await conn.QueryAsync<Role, Permission, Role>(
            @"SELECT r.id, r.tenant_id AS TenantId, r.name, r.code, r.description, r.color,
                     r.is_system AS IsSystem, r.is_active AS IsActive,
                     r.created_at AS CreatedAt, r.updated_at AS UpdatedAt,
                     p.id, p.name, p.code, p.resource, p.action, p.description,
                     p.created_at AS CreatedAt, p.updated_at AS UpdatedAt
              FROM auth_role r
              LEFT JOIN auth_role_permission rp ON rp.role_id = r.id AND rp.tenant_id = r.tenant_id
              LEFT JOIN auth_permission p ON p.id = rp.permission_id
              WHERE r.id = @Id AND r.tenant_id = @TenantId",
            (role, permission) =>
            {
                if (!roleDict.TryGetValue(role.Id, out var existingRole))
                {
                    existingRole = role;
                    existingRole.Permissions = new List<Permission>();
                    roleDict[role.Id] = existingRole;
                }
                if (permission != null && permission.Id > 0)
                    existingRole.Permissions.Add(permission);
                return existingRole;
            },
            new { Id = id, TenantId = tenantId },
            splitOn: "id");

        return roleDict.Values.FirstOrDefault();
    }

    public async Task<List<Permission>> GetAllPermissions()
    {
        using var conn = _db.CreateConnection();
        var result = await conn.QueryAsync<Permission>(
            @"SELECT id, name, code, resource, action, description,
                     created_at AS CreatedAt, updated_at AS UpdatedAt
              FROM auth_permission ORDER BY resource, action");
        return result.ToList();
    }

    public async Task SetPermissions(int roleId, int[] permissionIds, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "DELETE FROM auth_role_permission WHERE role_id = @RoleId AND tenant_id = @TenantId",
            new { RoleId = roleId, TenantId = tenantId });

        foreach (var permId in permissionIds)
        {
            await conn.ExecuteAsync(
                @"INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
                  VALUES (@TenantId, @RoleId, @PermId, NOW(), NOW())",
                new { TenantId = tenantId, RoleId = roleId, PermId = permId });
        }
    }
}
