using Dapper;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDapperContext _db;

    public EmployeeRepository(IDapperContext db) => _db = db;

    public async Task<PagedResponse<EmployeeListDto>> GetList(EmployeeFilterDto filter, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var offset = (filter.Page - 1) * filter.PageSize;
        var conditions = new List<string> { "e.tenant_id = @TenantId" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);
        parameters.Add("PageSize", filter.PageSize);
        parameters.Add("Offset", offset);

        if (!string.IsNullOrEmpty(filter.Search))
        {
            conditions.Add(@"(CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) ILIKE @Search
                             OR p.name ILIKE @Search
                             OR e.email ILIKE @Search
                             OR e.phone LIKE @Search)");
            parameters.Add("Search", $"%{filter.Search}%");
        }

        if (filter.DepartmentId.HasValue)
        {
            conditions.Add("e.department_id = @DepartmentId");
            parameters.Add("DepartmentId", filter.DepartmentId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            conditions.Add("e.is_active = @IsActive");
            parameters.Add("IsActive", filter.IsActive.Value);
        }

        var where = "WHERE " + string.Join(" AND ", conditions);

        var total = await conn.ExecuteScalarAsync<int>(
            $@"SELECT COUNT(*) FROM org_employee e
               LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
               {where}", parameters);

        var employees = await conn.QueryAsync<EmployeeListDto>(
            $@"SELECT e.id, e.first_name AS FirstName, e.last_name AS LastName, e.middle_name AS MiddleName,
                      p.name AS Position, e.position_id AS PositionId,
                      e.email, e.phone,
                      e.department_id AS DepartmentId, d.name AS DepartmentName,
                      e.hire_date AS HireDate, e.dismiss_date AS DismissDate, e.is_active AS IsActive
               FROM org_employee e
               LEFT JOIN org_department d ON d.id = e.department_id AND d.tenant_id = @TenantId
               LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
               {where}
               ORDER BY e.last_name, e.first_name
               LIMIT @PageSize OFFSET @Offset", parameters);

        var list = employees.ToList();

        // Fetch specializations for all employees in the page
        if (list.Count > 0)
        {
            var ids = list.Select(e => e.Id).ToArray();
            var specs = await conn.QueryAsync<(int EmployeeId, SpecializationItemDto Spec)>(
                @"SELECT es.employee_id AS EmployeeId,
                         es.id, s.name, s.code,
                         es.certificate_number AS CertificateNumber,
                         es.certificate_issued AS CertificateIssued,
                         es.certificate_expires AS CertificateExpires
                  FROM org_employee_specialization es
                  JOIN org_ref_specialization s ON s.id = es.specialization_id
                  WHERE es.employee_id = ANY(@Ids) AND es.tenant_id = @TenantId",
                new { Ids = ids, TenantId = tenantId });

            // Dapper maps flat rows — we need to split manually
            var specRows = await conn.QueryAsync(
                @"SELECT es.employee_id, es.id, s.name, s.code,
                         es.certificate_number, es.certificate_issued, es.certificate_expires
                  FROM org_employee_specialization es
                  JOIN org_ref_specialization s ON s.id = es.specialization_id
                  WHERE es.employee_id = ANY(@Ids) AND es.tenant_id = @TenantId",
                new { Ids = ids, TenantId = tenantId });

            var specLookup = new Dictionary<int, List<SpecializationItemDto>>();
            foreach (var row in specRows)
            {
                var dict = (IDictionary<string, object>)row;
                var empId = (int)dict["employee_id"];
                if (!specLookup.ContainsKey(empId))
                    specLookup[empId] = new List<SpecializationItemDto>();
                specLookup[empId].Add(new SpecializationItemDto
                {
                    Id = (int)dict["id"],
                    Name = (string)dict["name"],
                    Code = dict["code"] as string,
                    CertificateNumber = dict["certificate_number"] as string,
                    CertificateIssued = dict["certificate_issued"] as DateTime?,
                    CertificateExpires = dict["certificate_expires"] as DateTime?
                });
            }

            foreach (var emp in list)
            {
                if (specLookup.TryGetValue(emp.Id, out var empSpecs))
                    emp.Specializations = empSpecs;
            }
        }

        return new PagedResponse<EmployeeListDto>
        {
            Items = list,
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<EmployeeDetailDto?> GetById(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var employee = await conn.QueryFirstOrDefaultAsync<EmployeeDetailDto>(
            @"SELECT e.id, e.first_name AS FirstName, e.last_name AS LastName, e.middle_name AS MiddleName,
                     p.name AS Position, e.position_id AS PositionId,
                     e.email, e.phone,
                     e.department_id AS DepartmentId, d.name AS DepartmentName,
                     e.hire_date AS HireDate, e.dismiss_date AS DismissDate, e.is_active AS IsActive,
                     e.user_account_id AS UserAccountId
              FROM org_employee e
              LEFT JOIN org_department d ON d.id = e.department_id AND d.tenant_id = @TenantId
              LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
              WHERE e.id = @Id AND e.tenant_id = @TenantId",
            new { Id = id, TenantId = tenantId });

        if (employee == null) return null;

        var specRows = await conn.QueryAsync(
            @"SELECT es.id, s.name, s.code,
                     es.certificate_number, es.certificate_issued, es.certificate_expires
              FROM org_employee_specialization es
              JOIN org_ref_specialization s ON s.id = es.specialization_id
              WHERE es.employee_id = @EmployeeId AND es.tenant_id = @TenantId",
            new { EmployeeId = id, TenantId = tenantId });

        employee.Specializations = specRows.Select(row =>
        {
            var dict = (IDictionary<string, object>)row;
            return new SpecializationItemDto
            {
                Id = (int)dict["id"],
                Name = (string)dict["name"],
                Code = dict["code"] as string,
                CertificateNumber = dict["certificate_number"] as string,
                CertificateIssued = dict["certificate_issued"] as DateTime?,
                CertificateExpires = dict["certificate_expires"] as DateTime?
            };
        }).ToList();

        return employee;
    }

    public async Task<int> Create(EmployeeCreateDto dto, int companyId, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            @"INSERT INTO org_employee (tenant_id, company_id, department_id, position_id,
                                        last_name, first_name, middle_name, phone, email,
                                        hire_date, is_active, created_at, created_by, updated_at, updated_by)
              VALUES (@TenantId, @CompanyId, @DepartmentId, @PositionId,
                      @LastName, @FirstName, @MiddleName, @Phone, @Email,
                      @HireDate, @IsActive, NOW(), @UserId, NOW(), @UserId)
              RETURNING id",
            new
            {
                TenantId = tenantId, CompanyId = companyId, dto.DepartmentId, dto.PositionId,
                dto.LastName, dto.FirstName, dto.MiddleName,
                Phone = dto.Phone ?? "", Email = dto.Email ?? "",
                dto.HireDate, dto.IsActive, UserId = userId
            });
    }

    public async Task Update(int id, EmployeeUpdateDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE org_employee SET
                department_id = @DepartmentId, position_id = @PositionId,
                last_name = @LastName, first_name = @FirstName, middle_name = @MiddleName,
                phone = @Phone, email = @Email,
                hire_date = @HireDate, dismiss_date = @DismissDate, is_active = @IsActive,
                updated_at = NOW(), updated_by = @UserId
              WHERE id = @Id AND tenant_id = @TenantId",
            new
            {
                dto.DepartmentId, dto.PositionId,
                dto.LastName, dto.FirstName, dto.MiddleName,
                Phone = dto.Phone ?? "", Email = dto.Email ?? "",
                dto.HireDate, dto.DismissDate, dto.IsActive,
                UserId = userId, Id = id, TenantId = tenantId
            });
    }

    public async Task Delete(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE org_employee SET is_active = false, dismiss_date = CURRENT_DATE, updated_at = NOW()
              WHERE id = @Id AND tenant_id = @TenantId",
            new { Id = id, TenantId = tenantId });
    }

    public async Task<List<EmployeeLookupDto>> GetLookup(string? search, bool onlyUnlinked, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var conditions = new List<string> { "e.is_active = true", "e.tenant_id = @TenantId" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);

        if (!string.IsNullOrEmpty(search))
        {
            conditions.Add("CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) ILIKE @Search");
            parameters.Add("Search", $"%{search}%");
        }

        if (onlyUnlinked)
        {
            conditions.Add("e.user_account_id IS NULL");
        }

        var where = "WHERE " + string.Join(" AND ", conditions);

        var rows = await conn.QueryAsync<EmployeeLookupDto>(
            $@"SELECT e.id,
                      CONCAT(e.last_name, ' ', e.first_name, COALESCE(' ' || e.middle_name, '')) AS Label,
                      p.name AS Position,
                      d.name AS DepartmentName,
                      e.email
               FROM org_employee e
               LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
               LEFT JOIN org_department d ON d.id = e.department_id AND d.tenant_id = @TenantId
               {where}
               ORDER BY e.last_name, e.first_name
               LIMIT 50", parameters);

        return rows.ToList();
    }

    public async Task SaveSpecializations(int employeeId, List<SpecializationCreateDto> specs, int tenantId)
    {
        using var conn = _db.CreateConnection();

        // Delete existing specializations
        await conn.ExecuteAsync(
            "DELETE FROM org_employee_specialization WHERE employee_id = @EmployeeId AND tenant_id = @TenantId",
            new { EmployeeId = employeeId, TenantId = tenantId });

        // Insert new
        foreach (var spec in specs)
        {
            await conn.ExecuteAsync(
                @"INSERT INTO org_employee_specialization (tenant_id, employee_id, specialization_id, is_primary,
                                                           certificate_series, certificate_number, certificate_issued, certificate_expires,
                                                           created_at, updated_at)
                  VALUES (@TenantId, @EmployeeId, @SpecializationId, @IsPrimary,
                          NULL, @CertificateNumber, @CertificateIssued, @CertificateExpires,
                          NOW(), NOW())",
                new
                {
                    TenantId = tenantId, EmployeeId = employeeId,
                    spec.SpecializationId, spec.IsPrimary,
                    spec.CertificateNumber, spec.CertificateIssued, spec.CertificateExpires
                });
        }
    }

    public async Task ClearHeadEmployee(int employeeId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE org_department SET head_employee_id = NULL, updated_at = NOW() WHERE head_employee_id = @Id AND tenant_id = @TenantId",
            new { Id = employeeId, TenantId = tenantId });
    }

    public async Task ClearUserAccount(int employeeId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE org_employee SET user_account_id = NULL, updated_at = NOW() WHERE id = @Id AND tenant_id = @TenantId",
            new { Id = employeeId, TenantId = tenantId });
    }
}
