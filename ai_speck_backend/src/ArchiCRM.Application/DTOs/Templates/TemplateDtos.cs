namespace ArchiCRM.Application.DTOs.Templates;

// ── List DTO (with aggregated counts) ────────────────────────────────────

public class TemplateListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int ContractTypeId { get; set; }
    public string? ContractTypeName { get; set; }
    public string? ContractTypeColor { get; set; }
    public int GroupCount { get; set; }
    public int ItemCount { get; set; }
    public int DocCount { get; set; }
    public int PaymentScheduleCount { get; set; }
    public bool IsActive { get; set; }
}

// ── Detail DTO (deep nested) ─────────────────────────────────────────────

public class TemplateDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int ContractTypeId { get; set; }
    public string? ContractTypeName { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
    public List<StageGroupDetailDto> StageGroups { get; set; } = new();
    public List<PaymentScheduleDetailDto> PaymentSchedule { get; set; } = new();
}

public class StageGroupDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<StageItemDetailDto> StageItems { get; set; } = new();
}

public class StageItemDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int PlannedDurationDays { get; set; }
    public int OffsetDays { get; set; }
    public string OffsetReference { get; set; } = string.Empty;
    public int SpecializationId { get; set; }
    public string? SpecializationName { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<RequiredDocDetailDto> RequiredDocs { get; set; } = new();
}

public class RequiredDocDetailDto
{
    public int Id { get; set; }
    public string DocName { get; set; } = string.Empty;
    public int DocTypeId { get; set; }
    public string? DocTypeName { get; set; }
    public int DocPurposeId { get; set; }
    public string? DocPurposeName { get; set; }
    public int? AuthorityId { get; set; }
    public string? AuthorityName { get; set; }
    public bool IsMandatory { get; set; }
    public bool HasExpiry { get; set; }
    public int? DefaultNotifyDays { get; set; }
    public int SortOrder { get; set; }
}

public class PaymentScheduleDetailDto
{
    public int Id { get; set; }
    public int ItemTypeId { get; set; }
    public string? ItemTypeName { get; set; }
    public int AmountModeId { get; set; }
    public string? AmountModeName { get; set; }
    public decimal AmountValue { get; set; }
    public int? TriggerStageGroupId { get; set; }
    public int? TriggerStageItemId { get; set; }
    public int? OffsetDaysFromContract { get; set; }
    public int PaymentTermDays { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
}

// ── Save DTO (Create / Update input) ─────────────────────────────────────

public class TemplateSaveDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int ContractTypeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public List<StageGroupSaveDto> StageGroups { get; set; } = new();
    public List<PaymentScheduleSaveDto> PaymentSchedule { get; set; } = new();
}

public class StageGroupSaveDto
{
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<StageItemSaveDto> StageItems { get; set; } = new();
}

public class StageItemSaveDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int PlannedDurationDays { get; set; }
    public int OffsetDays { get; set; }
    public string OffsetReference { get; set; } = "contract_start";
    public int SpecializationId { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<RequiredDocSaveDto> RequiredDocs { get; set; } = new();
}

public class RequiredDocSaveDto
{
    public string DocName { get; set; } = string.Empty;
    public int DocTypeId { get; set; }
    public int DocPurposeId { get; set; }
    public int? AuthorityId { get; set; }
    public bool IsMandatory { get; set; } = true;
    public bool HasExpiry { get; set; }
    public int? DefaultNotifyDays { get; set; }
    public int SortOrder { get; set; }
}

public class PaymentScheduleSaveDto
{
    public int ItemTypeId { get; set; }
    public int AmountModeId { get; set; }
    public decimal AmountValue { get; set; }
    public int? TriggerStageGroupId { get; set; }
    public int? TriggerStageItemId { get; set; }
    public int? OffsetDaysFromContract { get; set; }
    public int PaymentTermDays { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; } = string.Empty;
}

// ── Filter DTO ───────────────────────────────────────────────────────────

public class TemplateFilterDto
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public int? ContractTypeId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Sort { get; set; }
}
