using FluentAssertions;
using ArchiCRM.Domain.Entities.Organization;
using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Tests.Entities.Organization;

public class EmployeeTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var employee = new Employee();

        employee.LastName.Should().Be(string.Empty);
        employee.FirstName.Should().Be(string.Empty);
        employee.MiddleName.Should().Be(string.Empty);
        employee.Phone.Should().Be(string.Empty);
        employee.Email.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsActiveDefaultsToTrue()
    {
        var employee = new Employee();

        employee.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var employee = new Employee();

        employee.DepartmentId.Should().BeNull();
        employee.UserAccountId.Should().BeNull();
        employee.DismissDate.Should().BeNull();
        employee.IdPhoto.Should().BeNull();
        employee.CreatedBy.Should().BeNull();
        employee.UpdatedBy.Should().BeNull();
    }

    [Fact]
    public void Employee_ImplementsIAuditableEntity()
    {
        var employee = new Employee();

        employee.Should().BeAssignableTo<IAuditableEntity>();
    }

    [Fact]
    public void FullName_AllNameParts_ReturnsLastFirstMiddle()
    {
        var employee = new Employee
        {
            LastName = "Иванов",
            FirstName = "Иван",
            MiddleName = "Иванович"
        };

        employee.FullName.Should().Be("Иванов Иван Иванович");
    }

    [Fact]
    public void FullName_EmptyMiddleName_ReturnsTrimmedLastFirst()
    {
        var employee = new Employee
        {
            LastName = "Петров",
            FirstName = "Петр",
            MiddleName = ""
        };

        employee.FullName.Should().Be("Петров Петр");
    }

    [Fact]
    public void FullName_AllPartsEmpty_ReturnsEmptyString()
    {
        var employee = new Employee();

        employee.FullName.Should().Be(string.Empty);
    }

    [Theory]
    [InlineData("Сидоров", "Алексей", "Петрович", "Сидоров Алексей Петрович")]
    [InlineData("Ким", "Анна", "", "Ким Анна")]
    [InlineData("Джон", "", "", "Джон")]
    public void FullName_VariousNameCombinations_ReturnsCorrectlyFormatted(
        string lastName, string firstName, string middleName, string expected)
    {
        var employee = new Employee
        {
            LastName = lastName,
            FirstName = firstName,
            MiddleName = middleName
        };

        employee.FullName.Should().Be(expected);
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var hireDate = new DateTime(2024, 1, 15);
        var dismissDate = new DateTime(2025, 6, 30);

        var employee = new Employee
        {
            Id = 7,
            TenantId = 1,
            CompanyId = 1,
            DepartmentId = 3,
            PositionId = 2,
            UserAccountId = 42,
            LastName = "Асанов",
            FirstName = "Бакыт",
            MiddleName = "Маратович",
            Phone = "+996700123456",
            Email = "asanov@archicom.kg",
            HireDate = hireDate,
            DismissDate = dismissDate,
            IsActive = false,
            IdPhoto = 100,
            CreatedAt = now,
            CreatedBy = 1,
            UpdatedAt = now,
            UpdatedBy = 2
        };

        employee.Id.Should().Be(7);
        employee.TenantId.Should().Be(1);
        employee.CompanyId.Should().Be(1);
        employee.DepartmentId.Should().Be(3);
        employee.PositionId.Should().Be(2);
        employee.UserAccountId.Should().Be(42);
        employee.LastName.Should().Be("Асанов");
        employee.FirstName.Should().Be("Бакыт");
        employee.MiddleName.Should().Be("Маратович");
        employee.Phone.Should().Be("+996700123456");
        employee.Email.Should().Be("asanov@archicom.kg");
        employee.HireDate.Should().Be(hireDate);
        employee.DismissDate.Should().Be(dismissDate);
        employee.IsActive.Should().BeFalse();
        employee.IdPhoto.Should().Be(100);
        employee.CreatedAt.Should().Be(now);
        employee.CreatedBy.Should().Be(1);
        employee.UpdatedAt.Should().Be(now);
        employee.UpdatedBy.Should().Be(2);
    }
}
