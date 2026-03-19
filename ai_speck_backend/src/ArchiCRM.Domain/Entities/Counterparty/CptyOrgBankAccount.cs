namespace ArchiCRM.Domain.Entities.Counterparty;

/// <summary>cpty_org_bank_account — Банковские счета организаций-контрагентов</summary>
public class CptyOrgBankAccount
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int OrganizationId { get; set; }        // FK → cpty_organization
    public string BankName { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string Bik { get; set; } = string.Empty;
    public int CurrencyId { get; set; }             // FK → fin_ref_currency (не строка!)
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
