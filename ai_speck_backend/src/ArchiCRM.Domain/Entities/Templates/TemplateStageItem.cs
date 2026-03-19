using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Templates;

/// <summary>
/// tmpl_stage_item — подэтап шаблона.
/// </summary>
public class TemplateStageItem : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int StageGroupTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int PlannedDurationDays { get; set; }
    public int OffsetDays { get; set; }
    public string OffsetReference { get; set; } = "contract_start";
    public int SpecializationId { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
