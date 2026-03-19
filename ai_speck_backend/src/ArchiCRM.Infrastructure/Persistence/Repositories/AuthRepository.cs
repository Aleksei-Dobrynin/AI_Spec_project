using Dapper;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Entities.Auth;
using ArchiCRM.Domain.Entities.Organization;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly IDapperContext _db;

    public AuthRepository(IDapperContext db) => _db = db;

    public async Task<UserAccount?> GetByLogin(string login, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await GetUserWithRoles(conn, "WHERE u.login = @Login AND u.tenant_id = @TenantId",
            new { Login = login, TenantId = tenantId });
    }

    public async Task<UserAccount?> GetByRefreshToken(string refreshToken)
    {
        using var conn = _db.CreateConnection();
        return await GetUserWithRoles(conn, "WHERE u.refresh_token = @Token", new { Token = refreshToken });
    }

    public async Task<UserAccount?> GetById(int userId)
    {
        using var conn = _db.CreateConnection();
        return await GetUserWithRoles(conn, "WHERE u.id = @Id", new { Id = userId });
    }

    public async Task<Employee?> GetEmployeeByUserId(int userId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Employee>(
            @"SELECT e.id, e.tenant_id AS TenantId, e.company_id AS CompanyId,
                     e.department_id AS DepartmentId, e.position_id AS PositionId,
                     e.user_account_id AS UserAccountId,
                     e.last_name AS LastName, e.first_name AS FirstName, e.middle_name AS MiddleName,
                     e.phone, e.email, e.hire_date AS HireDate, e.dismiss_date AS DismissDate,
                     e.is_active AS IsActive, e.idphoto AS IdPhoto
              FROM org_employee e
              WHERE e.user_account_id = @UserId AND e.tenant_id = @TenantId",
            new { UserId = userId, TenantId = tenantId });
    }

    public async Task<string?> GetPositionName(int positionId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<string?>(
            "SELECT name FROM org_ref_employee_position WHERE id = @Id AND tenant_id = @TenantId",
            new { Id = positionId, TenantId = tenantId });
    }

    public async Task UpdateRefreshToken(int userId, string? token, DateTime? expires)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE auth_user_account SET refresh_token = @Token, refresh_token_expires = @Expires, updated_at = NOW() WHERE id = @Id",
            new { Id = userId, Token = token, Expires = expires });
    }

    public async Task UpdateLastLogin(int userId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE auth_user_account SET last_login = NOW(), updated_at = NOW() WHERE id = @Id",
            new { Id = userId });
    }

    public async Task UpdatePasswordHash(int userId, string passwordHash)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE auth_user_account SET password_hash = @Hash, updated_at = NOW() WHERE id = @Id",
            new { Id = userId, Hash = passwordHash });
    }

    private async Task<UserAccount?> GetUserWithRoles(System.Data.IDbConnection conn, string whereClause, object param)
    {
        var userDict = new Dictionary<int, UserAccount>();
        var roleDict = new Dictionary<int, Role>();

        await conn.QueryAsync<UserAccount, Role, Permission, UserAccount>(
            $@"SELECT u.id, u.tenant_id AS TenantId, u.login, u.email,
                      u.password_hash AS PasswordHash,
                      u.is_active AS IsActive, u.last_login AS LastLogin,
                      u.refresh_token AS RefreshToken,
                      u.refresh_token_expires AS RefreshTokenExpires,
                      u.created_at AS CreatedAt, u.updated_at AS UpdatedAt,
                      u.created_by AS CreatedBy, u.updated_by AS UpdatedBy,
                      r.id, r.tenant_id AS TenantId, r.name, r.code, r.description,
                      r.is_system AS IsSystem, r.is_active AS IsActive,
                      r.created_at AS CreatedAt, r.updated_at AS UpdatedAt,
                      p.id, p.name, p.code, p.resource, p.action, p.description,
                      p.created_at AS CreatedAt, p.updated_at AS UpdatedAt
               FROM auth_user_account u
               LEFT JOIN auth_user_role ur ON ur.user_account_id = u.id
               LEFT JOIN auth_role r ON r.id = ur.role_id
               LEFT JOIN auth_role_permission rp ON rp.role_id = r.id
               LEFT JOIN auth_permission p ON p.id = rp.permission_id
               {whereClause}",
            (user, role, permission) =>
            {
                if (!userDict.TryGetValue(user.Id, out var existingUser))
                {
                    existingUser = user;
                    existingUser.Roles = new List<Role>();
                    userDict[user.Id] = existingUser;
                }

                if (role != null && role.Id > 0)
                {
                    if (!roleDict.TryGetValue(role.Id, out var existingRole))
                    {
                        existingRole = role;
                        existingRole.Permissions = new List<Permission>();
                        roleDict[role.Id] = existingRole;
                        existingUser.Roles.Add(existingRole);
                    }

                    if (permission != null && permission.Id > 0)
                    {
                        if (!existingRole.Permissions.Any(p => p.Id == permission.Id))
                            existingRole.Permissions.Add(permission);
                    }
                }

                return existingUser;
            },
            param,
            splitOn: "id,id,id");

        return userDict.Values.FirstOrDefault();
    }
}
