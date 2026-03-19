using FluentAssertions;
using ArchiCRM.Domain.Entities.Organization;
using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Tests.Entities.Organization;

public class DepartmentTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var department = new Department();

        department.Name.Should().Be(string.Empty);
        department.Code.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsActiveDefaultsToTrue()
    {
        var department = new Department();

        department.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var department = new Department();

        department.ParentId.Should().BeNull();
        department.HeadEmployeeId.Should().BeNull();
        department.CreatedBy.Should().BeNull();
        department.UpdatedBy.Should().BeNull();
    }

    [Fact]
    public void Constructor_NewInstance_SortOrderDefaultsToZero()
    {
        var department = new Department();

        department.SortOrder.Should().Be(0);
    }

    [Fact]
    public void Department_ImplementsIAuditableEntity()
    {
        var department = new Department();

        department.Should().BeAssignableTo<IAuditableEntity>();
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var department = new Department
        {
            Id = 3,
            TenantId = 1,
            CompanyId = 1,
            ParentId = 2,
            Name = "Отдел проектирования",
            Code = "PROJ",
            HeadEmployeeId = 10,
            SortOrder = 5,
            IsActive = false,
            CreatedAt = now,
            CreatedBy = 1,
            UpdatedAt = now,
            UpdatedBy = 2
        };

        department.Id.Should().Be(3);
        department.TenantId.Should().Be(1);
        department.CompanyId.Should().Be(1);
        department.ParentId.Should().Be(2);
        department.Name.Should().Be("Отдел проектирования");
        department.Code.Should().Be("PROJ");
        department.HeadEmployeeId.Should().Be(10);
        department.SortOrder.Should().Be(5);
        department.IsActive.Should().BeFalse();
        department.CreatedAt.Should().Be(now);
        department.CreatedBy.Should().Be(1);
        department.UpdatedAt.Should().Be(now);
        department.UpdatedBy.Should().Be(2);
    }

    [Fact]
    public void ParentId_SetToNull_IndicatesRootDepartment()
    {
        var department = new Department
        {
            Name = "Корневой отдел",
            ParentId = null
        };

        department.ParentId.Should().BeNull();
    }
}
