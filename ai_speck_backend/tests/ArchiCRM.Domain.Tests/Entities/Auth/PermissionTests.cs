using FluentAssertions;
using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Domain.Tests.Entities.Auth;

public class PermissionTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var permission = new Permission();

        permission.Name.Should().Be(string.Empty);
        permission.Code.Should().Be(string.Empty);
        permission.Resource.Should().Be(string.Empty);
        permission.Action.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_DescriptionDefaultsToNull()
    {
        var permission = new Permission();

        permission.Description.Should().BeNull();
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var permission = new Permission
        {
            Id = 10,
            Name = "Чтение объектов",
            Code = "objects.read",
            Resource = "objects",
            Action = "read",
            Description = "Разрешение на чтение объектов",
            CreatedAt = now,
            UpdatedAt = now
        };

        permission.Id.Should().Be(10);
        permission.Name.Should().Be("Чтение объектов");
        permission.Code.Should().Be("objects.read");
        permission.Resource.Should().Be("objects");
        permission.Action.Should().Be("read");
        permission.Description.Should().Be("Разрешение на чтение объектов");
        permission.CreatedAt.Should().Be(now);
        permission.UpdatedAt.Should().Be(now);
    }

    [Theory]
    [InlineData("objects", "read", "objects.read")]
    [InlineData("contracts", "write", "contracts.write")]
    [InlineData("employees", "delete", "employees.delete")]
    public void Properties_ResourceAndAction_CanBeSetIndependently(string resource, string action, string code)
    {
        var permission = new Permission
        {
            Resource = resource,
            Action = action,
            Code = code
        };

        permission.Resource.Should().Be(resource);
        permission.Action.Should().Be(action);
        permission.Code.Should().Be(code);
    }
}
