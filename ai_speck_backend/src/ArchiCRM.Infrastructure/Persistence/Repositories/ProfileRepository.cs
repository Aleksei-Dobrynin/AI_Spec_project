using Dapper;
using ArchiCRM.Application.DTOs.Profile;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class ProfileRepository : IProfileRepository
{
    private readonly IDapperContext _db;

    public ProfileRepository(IDapperContext db) => _db = db;

    public async Task<EmployeeProfileDto?> GetProfile(int userId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var profile = await conn.QueryFirstOrDefaultAsync<EmployeeProfileDto>(
            @"SELECT u.id AS UserId, u.login, u.email,
                     CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) AS FullName,
                     e.phone, d.name AS Department, pos.name AS Position,
                     e.idphoto, e.hire_date AS HireDate
              FROM auth_user_account u
              LEFT JOIN org_employee e ON e.user_account_id = u.id AND e.tenant_id = @TenantId
              LEFT JOIN org_department d ON d.id = e.department_id
              LEFT JOIN org_ref_employee_position pos ON pos.id = e.position_id
              WHERE u.id = @UserId AND u.tenant_id = @TenantId",
            new { UserId = userId, TenantId = tenantId });

        if (profile == null) return null;

        var roles = await conn.QueryAsync<string>(
            @"SELECT r.code FROM auth_user_role ur
              JOIN auth_role r ON r.id = ur.role_id
              WHERE ur.user_account_id = @UserId",
            new { UserId = userId });
        profile.Roles = roles.ToArray();

        var specs = await conn.QueryAsync<string>(
            @"SELECT s.name FROM org_employee_specialization es
              JOIN org_ref_specialization s ON s.id = es.specialization_id
              JOIN org_employee e ON e.id = es.employee_id
              WHERE e.user_account_id = @UserId AND e.tenant_id = @TenantId",
            new { UserId = userId, TenantId = tenantId });
        profile.Specializations = specs.ToArray();

        return profile;
    }

    public async Task UpdatePhone(int userId, string? phone, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE org_employee SET phone = @Phone, updated_at = NOW()
              WHERE user_account_id = @UserId AND tenant_id = @TenantId",
            new { UserId = userId, Phone = phone, TenantId = tenantId });
    }

    public async Task UpdateEmail(int userId, string? email)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("UPDATE auth_user_account SET email = @Email, updated_at = NOW() WHERE id = @Id",
            new { Id = userId, Email = email });
    }

    public async Task UpdateAvatarUrl(int userId, string avatarUrl, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE org_employee SET updated_at = NOW()
              WHERE user_account_id = @UserId AND tenant_id = @TenantId",
            new { UserId = userId, TenantId = tenantId });
    }
}
