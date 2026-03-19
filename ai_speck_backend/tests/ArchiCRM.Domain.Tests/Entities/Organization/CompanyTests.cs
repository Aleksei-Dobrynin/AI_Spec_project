using FluentAssertions;
using ArchiCRM.Domain.Entities.Organization;
using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Tests.Entities.Organization;

public class CompanyTests
{
    [Fact]
    public void Constructor_NewInstance_NameDefaultsToEmpty()
    {
        var company = new Company();

        company.Name.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsActiveDefaultsToTrue()
    {
        var company = new Company();

        company.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var company = new Company();

        company.ShortName.Should().BeNull();
        company.LegalFormId.Should().BeNull();
        company.Inn.Should().BeNull();
        company.Okpo.Should().BeNull();
        company.Address.Should().BeNull();
        company.HeadOfOrgId.Should().BeNull();
        company.Phone.Should().BeNull();
        company.Email.Should().BeNull();
        company.LogoPath.Should().BeNull();
        company.CreatedBy.Should().BeNull();
        company.UpdatedBy.Should().BeNull();
    }

    [Fact]
    public void Company_ImplementsIAuditableEntity()
    {
        var company = new Company();

        company.Should().BeAssignableTo<IAuditableEntity>();
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var company = new Company
        {
            Id = 1,
            TenantId = 1,
            Name = "Архитектурная компания",
            ShortName = "АрхиКом",
            LegalFormId = 2,
            Inn = "123456789012",
            Okpo = "12345678",
            Address = "г. Бишкек, ул. Чуй, 1",
            HeadOfOrgId = 5,
            Phone = "+996555123456",
            Email = "info@archicom.kg",
            LogoPath = "/logos/archicom.png",
            IsActive = true,
            CreatedAt = now,
            CreatedBy = 1,
            UpdatedAt = now,
            UpdatedBy = 2
        };

        company.Id.Should().Be(1);
        company.TenantId.Should().Be(1);
        company.Name.Should().Be("Архитектурная компания");
        company.ShortName.Should().Be("АрхиКом");
        company.LegalFormId.Should().Be(2);
        company.Inn.Should().Be("123456789012");
        company.Okpo.Should().Be("12345678");
        company.Address.Should().Be("г. Бишкек, ул. Чуй, 1");
        company.HeadOfOrgId.Should().Be(5);
        company.Phone.Should().Be("+996555123456");
        company.Email.Should().Be("info@archicom.kg");
        company.LogoPath.Should().Be("/logos/archicom.png");
        company.IsActive.Should().BeTrue();
        company.CreatedAt.Should().Be(now);
        company.CreatedBy.Should().Be(1);
        company.UpdatedAt.Should().Be(now);
        company.UpdatedBy.Should().Be(2);
    }

    [Fact]
    public void IAuditableEntity_CastToInterface_ExposesAuditProperties()
    {
        var now = DateTime.UtcNow;
        var company = new Company
        {
            CreatedAt = now,
            CreatedBy = 1,
            UpdatedAt = now,
            UpdatedBy = 2
        };

        IAuditableEntity auditable = company;

        auditable.CreatedAt.Should().Be(now);
        auditable.CreatedBy.Should().Be(1);
        auditable.UpdatedAt.Should().Be(now);
        auditable.UpdatedBy.Should().Be(2);
    }
}
