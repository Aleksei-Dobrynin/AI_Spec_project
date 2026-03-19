using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class TemplateSaveValidatorTests
{
    private readonly TemplateSaveValidator _validator = new();

    private static TemplateSaveDto ValidDto() => new()
    {
        Name = "Шаблон проектирования",
        Code = "design_template_01",
        ContractTypeId = 1,
        SortOrder = 0,
        IsActive = true,
        Description = "Описание шаблона",
        StageGroups = new List<StageGroupSaveDto>
        {
            new()
            {
                Name = "Группа этапов 1",
                SortOrder = 1,
                StageItems = new List<StageItemSaveDto>
                {
                    ValidStageItem()
                }
            }
        },
        PaymentSchedule = new List<PaymentScheduleSaveDto>
        {
            ValidPaymentSchedule()
        }
    };

    private static StageItemSaveDto ValidStageItem() => new()
    {
        Name = "Подэтап 1",
        Code = "STAGE_01",
        PlannedDurationDays = 10,
        OffsetDays = 0,
        OffsetReference = "contract_start",
        SpecializationId = 1,
        SortOrder = 1,
        RequiredDocs = new List<RequiredDocSaveDto>
        {
            ValidRequiredDoc()
        }
    };

    private static RequiredDocSaveDto ValidRequiredDoc() => new()
    {
        DocName = "Техническое задание",
        DocTypeId = 1,
        DocPurposeId = 1,
        IsMandatory = true,
        SortOrder = 1
    };

    private static PaymentScheduleSaveDto ValidPaymentSchedule() => new()
    {
        ItemTypeId = 1,
        AmountModeId = 1,
        AmountValue = 1000m,
        PaymentTermDays = 30,
        SortOrder = 1
    };

    // ══════════════════════════════════════════════════════════════════════════
    //  Root TemplateSaveDto
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // ── Name ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Name_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.Name = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Name_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.Name = new string('А', 256);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    // ── Code ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Code_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.Code = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Code");
    }

    [Fact]
    public async Task Code_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.Code = new string('a', 101);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Code");
    }

    [Theory]
    [InlineData("Invalid-Code")]
    [InlineData("UPPERCASE")]
    [InlineData("has space")]
    [InlineData("спецсимволы")]
    public async Task Code_WhenInvalidFormat_ShouldFail(string code)
    {
        var dto = ValidDto();
        dto.Code = code;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Code");
    }

    [Theory]
    [InlineData("valid_code")]
    [InlineData("template01")]
    [InlineData("a")]
    [InlineData("code_with_123")]
    public async Task Code_WhenValidFormat_ShouldPass(string code)
    {
        var dto = ValidDto();
        dto.Code = code;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Code");
    }

    // ── ContractTypeId ──────────────────────────────────────────────────────

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ContractTypeId_WhenZeroOrNegative_ShouldFail(int id)
    {
        var dto = ValidDto();
        dto.ContractTypeId = id;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ContractTypeId");
    }

    // ── SortOrder ───────────────────────────────────────────────────────────

    [Fact]
    public async Task SortOrder_WhenNegative_ShouldFail()
    {
        var dto = ValidDto();
        dto.SortOrder = -1;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "SortOrder");
    }

    [Fact]
    public async Task SortOrder_WhenZero_ShouldPass()
    {
        var dto = ValidDto();
        dto.SortOrder = 0;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "SortOrder");
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  Nested StageGroupSaveDto
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task StageGroup_Name_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].Name = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Name") && e.PropertyName.Contains("StageGroups"));
    }

    [Fact]
    public async Task StageGroup_Name_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].Name = new string('А', 256);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("StageGroups"));
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  Nested StageItemSaveDto
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task StageItem_Name_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].Name = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("StageItems") && e.PropertyName.Contains("Name"));
    }

    [Fact]
    public async Task StageItem_Code_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].Code = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("StageItems") && e.PropertyName.Contains("Code"));
    }

    [Theory]
    [InlineData("lowercase")]
    [InlineData("Mixed_Case")]
    [InlineData("HAS SPACE")]
    [InlineData("special-chars")]
    public async Task StageItem_Code_WhenInvalidFormat_ShouldFail(string code)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].Code = code;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("StageItems") && e.PropertyName.Contains("Code"));
    }

    [Theory]
    [InlineData("VALID_CODE")]
    [InlineData("STAGE01")]
    [InlineData("A")]
    [InlineData("CODE_WITH_123")]
    public async Task StageItem_Code_WhenValidFormat_ShouldPass(string code)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].Code = code;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName.Contains("StageItems") && e.PropertyName.Contains("Code"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task StageItem_PlannedDurationDays_WhenZeroOrNegative_ShouldFail(int days)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].PlannedDurationDays = days;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("PlannedDurationDays"));
    }

    [Fact]
    public async Task StageItem_OffsetDays_WhenNegative_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].OffsetDays = -1;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("OffsetDays"));
    }

    [Theory]
    [InlineData("contract_start")]
    [InlineData("previous_item")]
    [InlineData("group_start")]
    public async Task StageItem_OffsetReference_WhenValidValue_ShouldPass(string value)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].OffsetReference = value;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName.Contains("OffsetReference"));
    }

    [Theory]
    [InlineData("invalid_value")]
    [InlineData("")]
    [InlineData("CONTRACT_START")]
    public async Task StageItem_OffsetReference_WhenInvalidValue_ShouldFail(string value)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].OffsetReference = value;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("OffsetReference"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task StageItem_SpecializationId_WhenZeroOrNegative_ShouldFail(int id)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].SpecializationId = id;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("SpecializationId"));
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  Nested RequiredDocSaveDto
    // ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task RequiredDoc_DocName_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].RequiredDocs[0].DocName = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("DocName"));
    }

    [Fact]
    public async Task RequiredDoc_DocName_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].RequiredDocs[0].DocName = new string('А', 256);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("DocName"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task RequiredDoc_DocTypeId_WhenZeroOrNegative_ShouldFail(int id)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].RequiredDocs[0].DocTypeId = id;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("DocTypeId"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task RequiredDoc_DocPurposeId_WhenZeroOrNegative_ShouldFail(int id)
    {
        var dto = ValidDto();
        dto.StageGroups[0].StageItems[0].RequiredDocs[0].DocPurposeId = id;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("DocPurposeId"));
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  Nested PaymentScheduleSaveDto
    // ══════════════════════════════════════════════════════════════════════════

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PaymentSchedule_ItemTypeId_WhenZeroOrNegative_ShouldFail(int id)
    {
        var dto = ValidDto();
        dto.PaymentSchedule[0].ItemTypeId = id;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("ItemTypeId"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PaymentSchedule_AmountModeId_WhenZeroOrNegative_ShouldFail(int id)
    {
        var dto = ValidDto();
        dto.PaymentSchedule[0].AmountModeId = id;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("AmountModeId"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PaymentSchedule_AmountValue_WhenZeroOrNegative_ShouldFail(int value)
    {
        var dto = ValidDto();
        dto.PaymentSchedule[0].AmountValue = value;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("AmountValue"));
    }

    [Fact]
    public async Task PaymentSchedule_PaymentTermDays_WhenNegative_ShouldFail()
    {
        var dto = ValidDto();
        dto.PaymentSchedule[0].PaymentTermDays = -1;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("PaymentTermDays"));
    }

    [Fact]
    public async Task PaymentSchedule_PaymentTermDays_WhenZero_ShouldPass()
    {
        var dto = ValidDto();
        dto.PaymentSchedule[0].PaymentTermDays = 0;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName.Contains("PaymentTermDays"));
    }

    // ── Empty nested collections ────────────────────────────────────────────

    [Fact]
    public async Task Validate_WhenNoStageGroupsOrPayments_ShouldPass()
    {
        var dto = ValidDto();
        dto.StageGroups = new List<StageGroupSaveDto>();
        dto.PaymentSchedule = new List<PaymentScheduleSaveDto>();

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }
}
