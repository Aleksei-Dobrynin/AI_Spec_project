using Dapper;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class CptyPersonRepository : ICptyPersonRepository
{
    private readonly IDapperContext _db;

    public CptyPersonRepository(IDapperContext db) => _db = db;

    public async Task<PagedResponse<CptyPersonListDto>> GetList(CptyPersonFilterDto filter, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var offset = (filter.Page - 1) * filter.PageSize;
        var conditions = new List<string> { "p.tenant_id = @TenantId", "p.is_deleted = false" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);
        parameters.Add("PageSize", filter.PageSize);
        parameters.Add("Offset", offset);

        if (!string.IsNullOrEmpty(filter.Search))
        {
            conditions.Add(@"(p.last_name ILIKE '%' || @Search || '%'
                           OR p.first_name ILIKE '%' || @Search || '%'
                           OR p.inn ILIKE '%' || @Search || '%')");
            parameters.Add("Search", filter.Search);
        }

        var where = "WHERE " + string.Join(" AND ", conditions);

        var total = await conn.ExecuteScalarAsync<int>(
            $@"SELECT COUNT(*) FROM cpty_person p {where}", parameters);

        var items = await conn.QueryAsync<CptyPersonListDto>(
            $@"SELECT
                   p.id,
                   p.last_name     AS LastName,
                   p.first_name    AS FirstName,
                   p.middle_name   AS MiddleName,
                   p.inn,
                   p.phone,
                   p.email,
                   p.birth_date    AS BirthDate,
                   0               AS ObjectCount
               FROM cpty_person p
               {where}
               ORDER BY p.last_name ASC, p.first_name ASC
               LIMIT @PageSize OFFSET @Offset", parameters);

        return new PagedResponse<CptyPersonListDto>
        {
            Items = items.ToList(),
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<CptyPersonDetailDto?> GetById(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<CptyPersonDetailDto>(
            @"SELECT
                  p.id,
                  p.last_name             AS LastName,
                  p.first_name            AS FirstName,
                  p.middle_name           AS MiddleName,
                  p.patronymic_variant    AS PatronymicVariant,
                  p.birth_date            AS BirthDate,
                  p.passport_id           AS PassportId,
                  p.passport_issued_by    AS PassportIssuedBy,
                  p.passport_issued_date  AS PassportIssuedDate,
                  p.inn,
                  p.phone,
                  p.email,
                  p.address
              FROM cpty_person p
              WHERE p.id = @Id AND p.tenant_id = @TenantId AND p.is_deleted = false",
            new { Id = id, TenantId = tenantId });
    }

    public async Task<int> Create(CptyPersonCreateDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            @"INSERT INTO cpty_person
                  (tenant_id, last_name, first_name, middle_name, patronymic_variant,
                   birth_date, passport_id, passport_issued_by, passport_issued_date,
                   inn, phone, email, address,
                   is_deleted, created_at, created_by, updated_at)
              VALUES
                  (@TenantId, @LastName, @FirstName, @MiddleName, @PatronymicVariant,
                   @BirthDate, @PassportId, @PassportIssuedBy, @PassportIssuedDate,
                   @Inn, @Phone, @Email, @Address,
                   false, NOW(), @UserId, NOW())
              RETURNING id",
            new
            {
                TenantId = tenantId, UserId = userId,
                dto.LastName, dto.FirstName, dto.MiddleName, dto.PatronymicVariant,
                dto.BirthDate, dto.PassportId, dto.PassportIssuedBy, dto.PassportIssuedDate,
                dto.Inn, dto.Phone, dto.Email, dto.Address
            });
    }

    public async Task Update(int id, CptyPersonCreateDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE cpty_person
              SET last_name            = @LastName,
                  first_name           = @FirstName,
                  middle_name          = @MiddleName,
                  patronymic_variant   = @PatronymicVariant,
                  birth_date           = @BirthDate,
                  passport_id          = @PassportId,
                  passport_issued_by   = @PassportIssuedBy,
                  passport_issued_date = @PassportIssuedDate,
                  inn                  = @Inn,
                  phone                = @Phone,
                  email                = @Email,
                  address              = @Address,
                  updated_at           = NOW(),
                  updated_by           = @UserId
              WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false",
            new
            {
                Id = id, TenantId = tenantId, UserId = userId,
                dto.LastName, dto.FirstName, dto.MiddleName, dto.PatronymicVariant,
                dto.BirthDate, dto.PassportId, dto.PassportIssuedBy, dto.PassportIssuedDate,
                dto.Inn, dto.Phone, dto.Email, dto.Address
            });
    }

    public async Task Delete(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE cpty_person
              SET is_deleted = true, deleted_at = NOW()
              WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false",
            new { Id = id, TenantId = tenantId });
    }
}
