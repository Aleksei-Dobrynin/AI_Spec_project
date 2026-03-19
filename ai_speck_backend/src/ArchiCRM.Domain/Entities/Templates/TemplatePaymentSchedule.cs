using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Templates;

/// <summary>
/// tmpl_payment_schedule — строка графика платежей шаблона.
/// </summary>
public class TemplatePaymentSchedule : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int ServiceTemplateId { get; set; }
    public int ItemTypeId { get; set; }
    public int AmountModeId { get; set; }
    public decimal AmountValue { get; set; }
    public int? TriggerStageGroupId { get; set; }
    public int? TriggerStageItemId { get; set; }
    public int? OffsetDaysFromContract { get; set; }
    public int PaymentTermDays { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
