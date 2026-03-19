using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Templates;

/// <summary>
/// tmpl_stage_group — группа этапов шаблона.
/// </summary>
public class TemplateStageGroup : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int ServiceTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
