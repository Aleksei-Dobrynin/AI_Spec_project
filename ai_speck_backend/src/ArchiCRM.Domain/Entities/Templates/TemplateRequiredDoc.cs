using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Templates;

/// <summary>
/// tmpl_required_doc — требуемый документ для подэтапа шаблона.
/// </summary>
public class TemplateRequiredDoc : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int StageItemTemplateId { get; set; }
    public string DocName { get; set; } = string.Empty;
    public int DocTypeId { get; set; }
    public int DocPurposeId { get; set; }
    public int? AuthorityId { get; set; }
    public bool IsMandatory { get; set; } = true;
    public bool HasExpiry { get; set; }
    public int? DefaultNotifyDays { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
