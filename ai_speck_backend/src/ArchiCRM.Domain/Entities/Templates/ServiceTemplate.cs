using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Templates;

/// <summary>
/// tmpl_service — шаблон услуги.
/// </summary>
public class ServiceTemplate : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int ContractTypeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
