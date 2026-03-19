namespace ArchiCRM.Application.DTOs.Organization;

public class CompanyDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public int? LegalFormId { get; set; }
    public string? LegalFormName { get; set; }
    public string? Inn { get; set; }
    public string? Okpo { get; set; }
    public string? Address { get; set; }
    public int? HeadOfOrgId { get; set; }
    public string? HeadOfOrgName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? LogoUrl { get; set; }
    public List<BankAccountDto> BankAccounts { get; set; } = new();
}

public class BankAccountDto
{
    public int Id { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string? Bik { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; }
}
