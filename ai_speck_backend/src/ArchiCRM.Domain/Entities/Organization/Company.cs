using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Organization;

public class Company : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public int? LegalFormId { get; set; }
    public string? Inn { get; set; }
    public string? Okpo { get; set; }
    public string? Address { get; set; }
    public int? HeadOfOrgId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? LogoPath { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
