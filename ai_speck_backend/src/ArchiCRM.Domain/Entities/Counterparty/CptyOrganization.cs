namespace ArchiCRM.Domain.Entities.Counterparty;

/// <summary>cpty_organization — Организации-контрагенты</summary>
public class CptyOrganization
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public int LegalFormId { get; set; }           // FK → org_ref_legal_form (не строка!)
    public string Address { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Okpo { get; set; } = string.Empty;
    public string DirectorName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
