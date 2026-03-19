using Dapper;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly IDapperContext _db;

    public CompanyRepository(IDapperContext db) => _db = db;

    public async Task<CompanyDetailDto?> GetByTenant(int tenantId)
    {
        using var conn = _db.CreateConnection();

        var company = await conn.QueryFirstOrDefaultAsync<CompanyDetailDto>(
            @"SELECT c.id, c.name, c.short_name AS ShortName,
                     c.legal_form_id AS LegalFormId, lf.name AS LegalFormName,
                     c.inn, c.okpo, c.address,
                     c.head_of_org_id AS HeadOfOrgId,
                     CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) AS HeadOfOrgName,
                     c.phone, c.email, c.logo_path AS LogoUrl
              FROM org_company c
              LEFT JOIN org_ref_legal_form lf ON lf.id = c.legal_form_id
              LEFT JOIN org_employee e ON e.id = c.head_of_org_id AND e.tenant_id = c.tenant_id
              WHERE c.tenant_id = @TenantId AND c.is_active = true
              LIMIT 1",
            new { TenantId = tenantId });

        if (company == null) return null;

        var accounts = await conn.QueryAsync<BankAccountDto>(
            @"SELECT ba.id, ba.bank_name AS BankName, ba.bank_account AS BankAccount,
                     ba.bik, ba.currency_id AS CurrencyId, cur.code AS CurrencyCode,
                     ba.is_primary AS IsPrimary, ba.is_active AS IsActive
              FROM org_bank_account ba
              LEFT JOIN fin_ref_currency cur ON cur.id = ba.currency_id
              WHERE ba.company_id = @CompanyId AND ba.tenant_id = @TenantId AND ba.is_active = true
              ORDER BY ba.is_primary DESC, ba.id",
            new { CompanyId = company.Id, TenantId = tenantId });

        company.BankAccounts = accounts.ToList();
        return company;
    }

    public async Task Update(CompanyUpdateDto dto, int companyId, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE org_company SET
                name = @Name, short_name = @ShortName,
                legal_form_id = @LegalFormId, inn = @Inn, okpo = @Okpo,
                address = @Address, head_of_org_id = @HeadOfOrgId,
                phone = @Phone, email = @Email,
                updated_at = NOW(), updated_by = @UserId
              WHERE id = @Id AND tenant_id = @TenantId",
            new
            {
                dto.Name, dto.ShortName, dto.LegalFormId, dto.Inn, dto.Okpo,
                dto.Address, dto.HeadOfOrgId, dto.Phone, dto.Email,
                UserId = userId, Id = companyId, TenantId = tenantId
            });
    }

    public async Task UpdateBankAccounts(List<BankAccountUpdateDto> accounts, int companyId, int tenantId)
    {
        using var conn = _db.CreateConnection();

        // Get existing account IDs
        var existingIds = (await conn.QueryAsync<int>(
            "SELECT id FROM org_bank_account WHERE company_id = @CompanyId AND tenant_id = @TenantId AND is_active = true",
            new { CompanyId = companyId, TenantId = tenantId })).ToHashSet();

        var incomingIds = accounts.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();

        // Soft-delete missing accounts
        var toDeactivate = existingIds.Except(incomingIds);
        foreach (var id in toDeactivate)
        {
            await conn.ExecuteAsync(
                "UPDATE org_bank_account SET is_active = false, updated_at = NOW() WHERE id = @Id AND tenant_id = @TenantId",
                new { Id = id, TenantId = tenantId });
        }

        foreach (var acc in accounts)
        {
            if (acc.Id > 0)
            {
                // Update existing
                await conn.ExecuteAsync(
                    @"UPDATE org_bank_account SET
                        bank_name = @BankName, bank_account = @BankAccount,
                        bik = @Bik, currency_id = @CurrencyId,
                        is_primary = @IsPrimary, updated_at = NOW()
                      WHERE id = @Id AND tenant_id = @TenantId",
                    new { acc.BankName, acc.BankAccount, acc.Bik, acc.CurrencyId, acc.IsPrimary, Id = acc.Id, TenantId = tenantId });
            }
            else
            {
                // Insert new
                await conn.ExecuteAsync(
                    @"INSERT INTO org_bank_account (tenant_id, company_id, bank_name, bank_account, bik, currency_id, is_primary, is_active, created_at, updated_at)
                      VALUES (@TenantId, @CompanyId, @BankName, @BankAccount, @Bik, @CurrencyId, @IsPrimary, true, NOW(), NOW())",
                    new { TenantId = tenantId, CompanyId = companyId, acc.BankName, acc.BankAccount, acc.Bik, acc.CurrencyId, acc.IsPrimary });
            }
        }
    }

    public async Task UpdateLogo(int companyId, string logoPath, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE org_company SET logo_path = @LogoPath, updated_at = NOW() WHERE id = @Id AND tenant_id = @TenantId",
            new { LogoPath = logoPath, Id = companyId, TenantId = tenantId });
    }
}
