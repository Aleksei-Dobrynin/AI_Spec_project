using Dapper;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class CptyOrganizationRepository : ICptyOrganizationRepository
{
    private readonly IDapperContext _db;

    public CptyOrganizationRepository(IDapperContext db) => _db = db;

    public async Task<PagedResponse<CptyOrgListDto>> GetList(CptyOrgFilterDto filter, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var offset = (filter.Page - 1) * filter.PageSize;
        var conditions = new List<string> { "o.tenant_id = @TenantId", "o.is_deleted = false" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);
        parameters.Add("PageSize", filter.PageSize);
        parameters.Add("Offset", offset);

        if (!string.IsNullOrEmpty(filter.Search))
        {
            conditions.Add(@"(o.name ILIKE '%' || @Search || '%'
                           OR o.short_name ILIKE '%' || @Search || '%'
                           OR o.inn ILIKE '%' || @Search || '%')");
            parameters.Add("Search", filter.Search);
        }

        if (filter.IsActive.HasValue)
        {
            conditions.Add("o.is_active = @IsActive");
            parameters.Add("IsActive", filter.IsActive.Value);
        }

        var where = "WHERE " + string.Join(" AND ", conditions);

        var total = await conn.ExecuteScalarAsync<int>(
            $@"SELECT COUNT(*)
               FROM cpty_organization o
               {where}", parameters);

        var items = await conn.QueryAsync<CptyOrgListDto>(
            $@"SELECT
                   o.id,
                   o.name,
                   o.short_name        AS ShortName,
                   lf.name             AS LegalFormName,
                   o.inn,
                   o.director_name     AS DirectorName,
                   o.phone,
                   o.email,
                   o.is_active         AS IsActive,
                   0                   AS ObjectCount
               FROM cpty_organization o
               LEFT JOIN org_ref_legal_form lf ON lf.id = o.legal_form_id
               {where}
               ORDER BY o.name ASC
               LIMIT @PageSize OFFSET @Offset", parameters);

        return new PagedResponse<CptyOrgListDto>
        {
            Items = items.ToList(),
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<CptyOrgDetailDto?> GetById(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();

        var org = await conn.QueryFirstOrDefaultAsync<CptyOrgDetailDto>(
            @"SELECT
                  o.id,
                  o.name,
                  o.short_name        AS ShortName,
                  o.legal_form_id     AS LegalFormId,
                  lf.name             AS LegalFormName,
                  o.address,
                  o.inn,
                  o.okpo,
                  o.director_name     AS DirectorName,
                  o.phone,
                  o.email,
                  o.is_active         AS IsActive
              FROM cpty_organization o
              LEFT JOIN org_ref_legal_form lf ON lf.id = o.legal_form_id
              WHERE o.id = @Id AND o.tenant_id = @TenantId AND o.is_deleted = false",
            new { Id = id, TenantId = tenantId });

        if (org == null) return null;

        org.BankAccounts = await GetBankAccounts(id, tenantId);

        return org;
    }

    public async Task<bool> ExistsByInn(string inn, int tenantId, int? excludeId = null)
    {
        using var conn = _db.CreateConnection();
        var sql = excludeId.HasValue
            ? "SELECT COUNT(*) FROM cpty_organization WHERE inn = @Inn AND tenant_id = @TenantId AND is_deleted = false AND id <> @ExcludeId"
            : "SELECT COUNT(*) FROM cpty_organization WHERE inn = @Inn AND tenant_id = @TenantId AND is_deleted = false";

        var count = await conn.ExecuteScalarAsync<int>(sql,
            new { Inn = inn, TenantId = tenantId, ExcludeId = excludeId ?? 0 });
        return count > 0;
    }

    public async Task<int> Create(CptyOrgCreateDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            @"INSERT INTO cpty_organization
                  (tenant_id, name, short_name, legal_form_id, address, inn, okpo,
                   director_name, phone, email, is_active, is_deleted,
                   created_at, created_by, updated_at)
              VALUES
                  (@TenantId, @Name, @ShortName, @LegalFormId, @Address, @Inn, @Okpo,
                   @DirectorName, @Phone, @Email, true, false,
                   NOW(), @UserId, NOW())
              RETURNING id",
            new
            {
                TenantId = tenantId,
                dto.Name, dto.ShortName, dto.LegalFormId, dto.Address,
                dto.Inn, dto.Okpo, dto.DirectorName, dto.Phone, dto.Email,
                UserId = userId
            });
    }

    public async Task Update(int id, CptyOrgUpdateDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE cpty_organization
              SET name          = @Name,
                  short_name    = @ShortName,
                  legal_form_id = @LegalFormId,
                  address       = @Address,
                  inn           = @Inn,
                  okpo          = @Okpo,
                  director_name = @DirectorName,
                  phone         = @Phone,
                  email         = @Email,
                  is_active     = @IsActive,
                  updated_at    = NOW(),
                  updated_by    = @UserId
              WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false",
            new
            {
                Id = id, TenantId = tenantId, UserId = userId,
                dto.Name, dto.ShortName, dto.LegalFormId, dto.Address,
                dto.Inn, dto.Okpo, dto.DirectorName, dto.Phone, dto.Email, dto.IsActive
            });
    }

    public async Task Delete(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE cpty_organization
              SET is_deleted = true, deleted_at = NOW()
              WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false",
            new { Id = id, TenantId = tenantId });
    }

    public async Task<List<CptyBankAccountDto>> GetBankAccounts(int organizationId, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.QueryAsync<CptyBankAccountDto>(
            @"SELECT
                  ba.id,
                  ba.bank_name        AS BankName,
                  ba.bank_account     AS BankAccount,
                  ba.bik,
                  ba.currency_id      AS CurrencyId,
                  c.name              AS CurrencyName,
                  c.code              AS CurrencyCode,
                  ba.is_primary       AS IsPrimary,
                  ba.is_active        AS IsActive
              FROM cpty_org_bank_account ba
              LEFT JOIN fin_ref_currency c ON c.id = ba.currency_id
              WHERE ba.organization_id = @OrgId
                AND ba.tenant_id = @TenantId
                AND ba.is_active = true
              ORDER BY ba.is_primary DESC, ba.bank_name",
            new { OrgId = organizationId, TenantId = tenantId });

        return rows.ToList();
    }

    public async Task SaveBankAccounts(int organizationId, List<CptyBankAccountSaveDto> bankAccounts, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();

        // Deactivate all existing accounts that are NOT in the incoming list
        var existingIds = bankAccounts
            .Where(b => b.Id.HasValue)
            .Select(b => b.Id!.Value)
            .ToArray();

        if (existingIds.Length > 0)
        {
            await conn.ExecuteAsync(
                @"UPDATE cpty_org_bank_account
                  SET is_active = false, updated_at = NOW(), updated_by = @UserId
                  WHERE organization_id = @OrgId AND tenant_id = @TenantId
                    AND id <> ALL(@ExistingIds)",
                new { OrgId = organizationId, TenantId = tenantId, ExistingIds = existingIds, UserId = userId });
        }
        else
        {
            // No existing IDs → deactivate all
            await conn.ExecuteAsync(
                @"UPDATE cpty_org_bank_account
                  SET is_active = false, updated_at = NOW(), updated_by = @UserId
                  WHERE organization_id = @OrgId AND tenant_id = @TenantId",
                new { OrgId = organizationId, TenantId = tenantId, UserId = userId });
        }

        foreach (var account in bankAccounts)
        {
            if (account.Id.HasValue)
            {
                // UPDATE existing
                await conn.ExecuteAsync(
                    @"UPDATE cpty_org_bank_account
                      SET bank_name    = @BankName,
                          bank_account = @BankAccount,
                          bik          = @Bik,
                          currency_id  = @CurrencyId,
                          is_primary   = @IsPrimary,
                          is_active    = @IsActive,
                          updated_at   = NOW(),
                          updated_by   = @UserId
                      WHERE id = @Id AND organization_id = @OrgId AND tenant_id = @TenantId",
                    new
                    {
                        account.Id, OrgId = organizationId, TenantId = tenantId, UserId = userId,
                        account.BankName, account.BankAccount, account.Bik,
                        account.CurrencyId, account.IsPrimary, account.IsActive
                    });
            }
            else
            {
                // INSERT new
                await conn.ExecuteAsync(
                    @"INSERT INTO cpty_org_bank_account
                          (tenant_id, organization_id, bank_name, bank_account, bik, currency_id,
                           is_primary, is_active, created_at, created_by, updated_at)
                      VALUES
                          (@TenantId, @OrgId, @BankName, @BankAccount, @Bik, @CurrencyId,
                           @IsPrimary, @IsActive, NOW(), @UserId, NOW())",
                    new
                    {
                        TenantId = tenantId, OrgId = organizationId, UserId = userId,
                        account.BankName, account.BankAccount, account.Bik,
                        account.CurrencyId, account.IsPrimary, account.IsActive
                    });
            }
        }
    }
}
