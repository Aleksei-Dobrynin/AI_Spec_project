using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Organization;

public class Department : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CompanyId { get; set; }
    public int? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int? HeadEmployeeId { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
