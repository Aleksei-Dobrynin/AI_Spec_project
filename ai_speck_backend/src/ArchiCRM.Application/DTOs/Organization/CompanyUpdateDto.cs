namespace ArchiCRM.Application.DTOs.Organization;

public class CompanyUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public int? LegalFormId { get; set; }
    public string? Inn { get; set; }
    public string? Okpo { get; set; }
    public string? Address { get; set; }
    public int? HeadOfOrgId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public List<BankAccountUpdateDto> BankAccounts { get; set; } = new();
}

public class BankAccountUpdateDto
{
    public int Id { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string? Bik { get; set; }
    public int? CurrencyId { get; set; }
    public bool IsPrimary { get; set; }
}
