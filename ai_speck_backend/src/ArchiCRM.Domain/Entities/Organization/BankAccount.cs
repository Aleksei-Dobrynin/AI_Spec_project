namespace ArchiCRM.Domain.Entities.Organization;

public class BankAccount
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CompanyId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccount_ { get; set; } = string.Empty;
    public string? Bik { get; set; }
    public int? CurrencyId { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; } = true;
}
