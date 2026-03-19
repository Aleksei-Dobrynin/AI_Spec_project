using Dapper;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly IDapperContext _db;

    public DepartmentRepository(IDapperContext db) => _db = db;

    public async Task<List<DepartmentNodeDto>> GetTree(int tenantId)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.QueryAsync<DepartmentNodeDto>(
            @"SELECT d.id, d.name, d.code, d.parent_id AS ParentId,
                     d.head_employee_id AS HeadEmployeeId, d.sort_order AS SortOrder,
                     CONCAT(e.last_name, ' ', LEFT(e.first_name, 1), '.', COALESCE(LEFT(e.middle_name, 1) || '.', '')) AS HeadEmployeeName,
                     (SELECT COUNT(*) FROM org_employee emp
                      WHERE emp.department_id = d.id AND emp.is_active = true AND emp.tenant_id = @TenantId
                     ) AS EmployeeCount
              FROM org_department d
              LEFT JOIN org_employee e ON e.id = d.head_employee_id AND e.tenant_id = @TenantId
              WHERE d.tenant_id = @TenantId AND d.is_active = true
              ORDER BY d.sort_order, d.name",
            new { TenantId = tenantId });

        return rows.ToList();
    }

    public async Task<List<DepartmentFlatDto>> GetFlatList(int tenantId)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.QueryAsync<DepartmentFlatDto>(
            @"SELECT id, name, code, parent_id AS ParentId
              FROM org_department
              WHERE tenant_id = @TenantId AND is_active = true
              ORDER BY sort_order, name",
            new { TenantId = tenantId });
        return rows.ToList();
    }

    public async Task<DepartmentFlatDto?> GetById(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<DepartmentFlatDto>(
            @"SELECT id, name, code, parent_id AS ParentId
              FROM org_department
              WHERE id = @Id AND tenant_id = @TenantId AND is_active = true",
            new { Id = id, TenantId = tenantId });
    }

    public async Task<int> Create(DepartmentCreateDto dto, int companyId, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();

        // Auto-generate code if not provided
        var code = !string.IsNullOrWhiteSpace(dto.Code)
            ? dto.Code
            : $"DEPT-{DateTime.UtcNow:yyyyMMddHHmmss}";

        // Get next sort_order among siblings
        var maxSort = await conn.ExecuteScalarAsync<int?>(
            @"SELECT MAX(sort_order) FROM org_department
              WHERE tenant_id = @TenantId AND is_active = true
                AND COALESCE(parent_id, 0) = COALESCE(@ParentId, 0)",
            new { TenantId = tenantId, dto.ParentId }) ?? 0;

        return await conn.ExecuteScalarAsync<int>(
            @"INSERT INTO org_department (tenant_id, company_id, parent_id, name, code, sort_order, is_active, created_at, created_by, updated_at, updated_by)
              VALUES (@TenantId, @CompanyId, @ParentId, @Name, @Code, @SortOrder, true, NOW(), @UserId, NOW(), @UserId)
              RETURNING id",
            new { TenantId = tenantId, CompanyId = companyId, dto.ParentId, dto.Name, Code = code, SortOrder = maxSort + 1, UserId = userId });
    }

    public async Task Update(int id, DepartmentUpdateDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE org_department SET
                name = @Name,
                code = COALESCE(@Code, code),
                updated_at = NOW(), updated_by = @UserId
              WHERE id = @Id AND tenant_id = @TenantId",
            new { dto.Name, dto.Code, UserId = userId, Id = id, TenantId = tenantId });
    }

    public async Task Delete(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE org_department SET is_active = false, updated_at = NOW() WHERE id = @Id AND tenant_id = @TenantId",
            new { Id = id, TenantId = tenantId });
    }

    public async Task<bool> HasChildren(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM org_department WHERE parent_id = @Id AND tenant_id = @TenantId AND is_active = true",
            new { Id = id, TenantId = tenantId }) > 0;
    }

    public async Task<bool> HasEmployees(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM org_employee WHERE department_id = @Id AND tenant_id = @TenantId AND is_active = true",
            new { Id = id, TenantId = tenantId }) > 0;
    }

    public async Task<bool> NameExists(string name, int? parentId, int tenantId, int? excludeId = null)
    {
        using var conn = _db.CreateConnection();
        var sql = @"SELECT COUNT(*) FROM org_department
                    WHERE name = @Name AND tenant_id = @TenantId AND is_active = true
                      AND COALESCE(parent_id, 0) = COALESCE(@ParentId, 0)";
        if (excludeId.HasValue)
            sql += " AND id != @ExcludeId";
        return await conn.ExecuteScalarAsync<int>(sql,
            new { Name = name, TenantId = tenantId, ParentId = parentId, ExcludeId = excludeId }) > 0;
    }

    public async Task<bool> CodeExists(string code, int tenantId, int? excludeId = null)
    {
        using var conn = _db.CreateConnection();
        var sql = "SELECT COUNT(*) FROM org_department WHERE code = @Code AND tenant_id = @TenantId AND is_active = true";
        if (excludeId.HasValue)
            sql += " AND id != @ExcludeId";
        return await conn.ExecuteScalarAsync<int>(sql,
            new { Code = code, TenantId = tenantId, ExcludeId = excludeId }) > 0;
    }
}
