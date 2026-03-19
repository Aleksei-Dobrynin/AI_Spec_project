using FluentAssertions;
using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Domain.Tests.Entities.Auth;

public class RoleTests
{
    [Fact]
    public void Constructor_NewInstance_StringPropertiesDefaultToEmpty()
    {
        var role = new Role();

        role.Name.Should().Be(string.Empty);
        role.Code.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsActiveDefaultsToTrue()
    {
        var role = new Role();

        role.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var role = new Role();

        role.Description.Should().BeNull();
        role.Color.Should().BeNull();
    }

    [Fact]
    public void Constructor_NewInstance_PermissionsDefaultsToEmptyList()
    {
        var role = new Role();

        role.Permissions.Should().NotBeNull();
        role.Permissions.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_NewInstance_IsSystemDefaultsToFalse()
    {
        var role = new Role();

        role.IsSystem.Should().BeFalse();
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var role = new Role
        {
            Id = 5,
            TenantId = 1,
            Name = "Администратор",
            Code = "admin",
            Description = "Полный доступ",
            Color = "#FF0000",
            IsSystem = true,
            IsActive = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        role.Id.Should().Be(5);
        role.TenantId.Should().Be(1);
        role.Name.Should().Be("Администратор");
        role.Code.Should().Be("admin");
        role.Description.Should().Be("Полный доступ");
        role.Color.Should().Be("#FF0000");
        role.IsSystem.Should().BeTrue();
        role.IsActive.Should().BeFalse();
        role.CreatedAt.Should().Be(now);
        role.UpdatedAt.Should().Be(now);
    }
}
