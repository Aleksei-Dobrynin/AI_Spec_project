using FluentAssertions;
using ArchiCRM.Domain.Entities.Templates;
using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Tests.Entities.Templates;

public class ServiceTemplateTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var template = new ServiceTemplate();

        template.Name.Should().Be(string.Empty);
        template.Code.Should().Be(string.Empty);
        template.Description.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsActiveDefaultsToTrue()
    {
        var template = new ServiceTemplate();

        template.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_SortOrderDefaultsToZero()
    {
        var template = new ServiceTemplate();

        template.SortOrder.Should().Be(0);
    }

    [Fact]
    public void ServiceTemplate_ImplementsIAuditableEntity()
    {
        var template = new ServiceTemplate();

        template.Should().BeAssignableTo<IAuditableEntity>();
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var template = new ServiceTemplate
        {
            Id = 1,
            TenantId = 1,
            Name = "Проектирование жилого дома",
            Code = "DESIGN_RESIDENTIAL",
            ContractTypeId = 3,
            Description = "Шаблон для проектирования жилых зданий",
            IsActive = true,
            SortOrder = 10,
            CreatedAt = now,
            CreatedBy = 1,
            UpdatedAt = now,
            UpdatedBy = 2
        };

        template.Id.Should().Be(1);
        template.TenantId.Should().Be(1);
        template.Name.Should().Be("Проектирование жилого дома");
        template.Code.Should().Be("DESIGN_RESIDENTIAL");
        template.ContractTypeId.Should().Be(3);
        template.Description.Should().Be("Шаблон для проектирования жилых зданий");
        template.IsActive.Should().BeTrue();
        template.SortOrder.Should().Be(10);
        template.CreatedAt.Should().Be(now);
        template.CreatedBy.Should().Be(1);
        template.UpdatedAt.Should().Be(now);
        template.UpdatedBy.Should().Be(2);
    }

    [Fact]
    public void Constructor_NewInstance_NullableAuditFieldsDefaultToNull()
    {
        var template = new ServiceTemplate();

        template.CreatedBy.Should().BeNull();
        template.UpdatedBy.Should().BeNull();
    }
}

public class TemplateStageGroupTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var group = new TemplateStageGroup();

        group.Name.Should().Be(string.Empty);
        group.Description.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_SortOrderDefaultsToZero()
    {
        var group = new TemplateStageGroup();

        group.SortOrder.Should().Be(0);
    }

    [Fact]
    public void TemplateStageGroup_ImplementsIAuditableEntity()
    {
        var group = new TemplateStageGroup();

        group.Should().BeAssignableTo<IAuditableEntity>();
    }
}

public class TemplateStageItemTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var item = new TemplateStageItem();

        item.Name.Should().Be(string.Empty);
        item.Code.Should().Be(string.Empty);
        item.Description.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_OffsetReferenceDefaultsToContractStart()
    {
        var item = new TemplateStageItem();

        item.OffsetReference.Should().Be("contract_start");
    }

    [Fact]
    public void TemplateStageItem_ImplementsIAuditableEntity()
    {
        var item = new TemplateStageItem();

        item.Should().BeAssignableTo<IAuditableEntity>();
    }
}

public class TemplatePaymentScheduleTests
{
    [Fact]
    public void Constructor_NewInstance_DescriptionDefaultsToEmpty()
    {
        var schedule = new TemplatePaymentSchedule();

        schedule.Description.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var schedule = new TemplatePaymentSchedule();

        schedule.TriggerStageGroupId.Should().BeNull();
        schedule.TriggerStageItemId.Should().BeNull();
        schedule.OffsetDaysFromContract.Should().BeNull();
    }

    [Fact]
    public void TemplatePaymentSchedule_ImplementsIAuditableEntity()
    {
        var schedule = new TemplatePaymentSchedule();

        schedule.Should().BeAssignableTo<IAuditableEntity>();
    }
}

public class TemplateRequiredDocTests
{
    [Fact]
    public void Constructor_NewInstance_DocNameDefaultsToEmpty()
    {
        var doc = new TemplateRequiredDoc();

        doc.DocName.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsMandatoryDefaultsToTrue()
    {
        var doc = new TemplateRequiredDoc();

        doc.IsMandatory.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_HasExpiryDefaultsToFalse()
    {
        var doc = new TemplateRequiredDoc();

        doc.HasExpiry.Should().BeFalse();
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var doc = new TemplateRequiredDoc();

        doc.AuthorityId.Should().BeNull();
        doc.DefaultNotifyDays.Should().BeNull();
    }

    [Fact]
    public void TemplateRequiredDoc_ImplementsIAuditableEntity()
    {
        var doc = new TemplateRequiredDoc();

        doc.Should().BeAssignableTo<IAuditableEntity>();
    }
}
