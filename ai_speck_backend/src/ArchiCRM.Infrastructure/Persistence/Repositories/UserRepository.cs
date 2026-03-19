using Dapper;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDapperContext _db;

    public UserRepository(IDapperContext db) => _db = db;

    public async Task<PagedResponse<UserListDto>> GetList(PagedRequest request, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var offset = (request.Page - 1) * request.PageSize;
        var conditions = new List<string> { "u.tenant_id = @TenantId" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);
        parameters.Add("PageSize", request.PageSize);
        parameters.Add("Offset", offset);

        if (!string.IsNullOrEmpty(request.Filter))
        {
            foreach (var part in request.Filter.Split(','))
            {
                var kv = part.Split(':', 2);
                if (kv.Length == 2)
                {
                    switch (kv[0].Trim().ToLower())
                    {
                        case "search":
                            conditions.Add("(u.login ILIKE @Search OR u.email ILIKE @Search)");
                            parameters.Add("Search", $"%{kv[1].Trim()}%");
                            break;
                        case "role":
                            conditions.Add("EXISTS (SELECT 1 FROM auth_user_role ur2 JOIN auth_role r2 ON r2.id = ur2.role_id WHERE ur2.user_account_id = u.id AND r2.code = @RoleCode)");
                            parameters.Add("RoleCode", kv[1].Trim());
                            break;
                    }
                }
            }
        }

        var where = "WHERE " + string.Join(" AND ", conditions);

        var total = await conn.ExecuteScalarAsync<int>(
            $"SELECT COUNT(*) FROM auth_user_account u {where}", parameters);

        var users = await conn.QueryAsync<UserListDto>(
            $@"SELECT u.id, u.login, u.email, u.is_active AS IsActive,
                      u.created_at AS CreatedAt, u.updated_at AS UpdatedAt,
                      e.id AS EmployeeId,
                      CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) AS EmployeeName
               FROM auth_user_account u
               LEFT JOIN org_employee e ON e.user_account_id = u.id AND e.tenant_id = u.tenant_id
               {where}
               ORDER BY u.id
               LIMIT @PageSize OFFSET @Offset", parameters);

        var userList = users.ToList();

        foreach (var user in userList)
        {
            var roles = await conn.QueryAsync<string>(
                @"SELECT r.code FROM auth_user_role ur
                  JOIN auth_role r ON r.id = ur.role_id
                  WHERE ur.user_account_id = @UserId",
                new { UserId = user.Id });
            user.Roles = roles.ToArray();
        }

        return new PagedResponse<UserListDto>
        {
            Items = userList,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<UserAccount?> GetById(int id)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<UserAccount>(
            @"SELECT id, tenant_id AS TenantId, login, email, password_hash AS PasswordHash,
                     is_active AS IsActive, last_login AS LastLogin,
                     created_at AS CreatedAt, updated_at AS UpdatedAt
              FROM auth_user_account WHERE id = @Id",
            new { Id = id });
    }

    public async Task<int> Create(string login, string? email, string passwordHash, bool isActive, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            @"INSERT INTO auth_user_account (tenant_id, login, email, password_hash, is_active, created_at, updated_at)
              VALUES (@TenantId, @Login, @Email, @Hash, @IsActive, NOW(), NOW())
              RETURNING id",
            new { TenantId = tenantId, Login = login, Email = email, Hash = passwordHash, IsActive = isActive });
    }

    public async Task Update(int id, string? login, string? email, bool? isActive)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE auth_user_account SET
                login = COALESCE(@Login, login),
                email = COALESCE(@Email, email),
                is_active = COALESCE(@IsActive, is_active),
                updated_at = NOW()
              WHERE id = @Id",
            new { Id = id, Login = login, Email = email, IsActive = isActive });
    }

    public async Task BindEmployee(int employeeId, int? userId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        if (userId.HasValue)
        {
            await conn.ExecuteAsync(
                "UPDATE org_employee SET user_account_id = NULL, updated_at = NOW() WHERE user_account_id = @UserId AND tenant_id = @TenantId",
                new { UserId = userId.Value, TenantId = tenantId });
        }
        await conn.ExecuteAsync(
            "UPDATE org_employee SET user_account_id = @UserId, updated_at = NOW() WHERE id = @EmpId AND tenant_id = @TenantId",
            new { UserId = userId, EmpId = employeeId, TenantId = tenantId });
    }

    public async Task UnbindEmployee(int userId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE org_employee SET user_account_id = NULL, updated_at = NOW() WHERE user_account_id = @UserId AND tenant_id = @TenantId",
            new { UserId = userId, TenantId = tenantId });
    }

    public async Task SetRoles(int userId, int[] roleIds, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "DELETE FROM auth_user_role WHERE user_account_id = @UserId AND tenant_id = @TenantId",
            new { UserId = userId, TenantId = tenantId });

        foreach (var roleId in roleIds)
        {
            await conn.ExecuteAsync(
                @"INSERT INTO auth_user_role (tenant_id, user_account_id, role_id, assigned_at, created_at, updated_at)
                  VALUES (@TenantId, @UserId, @RoleId, NOW(), NOW(), NOW())",
                new { TenantId = tenantId, UserId = userId, RoleId = roleId });
        }
    }

    public async Task<List<(int Id, string Code)>> GetRolesByCodes(string[] codes, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var result = await conn.QueryAsync<(int Id, string Code)>(
            "SELECT id, code FROM auth_role WHERE code = ANY(@Codes) AND tenant_id = @TenantId",
            new { Codes = codes, TenantId = tenantId });
        return result.ToList();
    }

    public async Task<bool> LoginExists(string login, int? excludeUserId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var sql = "SELECT COUNT(*) FROM auth_user_account WHERE login = @Login AND tenant_id = @TenantId";
        if (excludeUserId.HasValue)
            sql += " AND id != @ExcludeId";
        return await conn.ExecuteScalarAsync<int>(sql,
            new { Login = login, TenantId = tenantId, ExcludeId = excludeUserId }) > 0;
    }

    public async Task Deactivate(int id)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE auth_user_account SET is_active = false, updated_at = NOW() WHERE id = @Id",
            new { Id = id });
    }
}
