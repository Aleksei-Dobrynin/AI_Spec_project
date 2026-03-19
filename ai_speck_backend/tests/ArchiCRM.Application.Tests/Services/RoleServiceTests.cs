using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Application.Tests.TestDataBuilders;
using ArchiCRM.Domain.Entities.Auth;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class RoleServiceTests
{
    private const int TenantId = 1;

    private readonly IRoleRepository _roleRepo;
    private readonly RoleService _sut;

    public RoleServiceTests()
    {
        _roleRepo = Substitute.For<IRoleRepository>();
        _sut = new RoleService(_roleRepo);
    }

    // ── Helper methods ─────────────────────────────────────────────────────

    private static Permission CreatePermission(int id, string code, string resource, string action, string? description = null) => new()
    {
        Id = id,
        Code = code,
        Resource = resource,
        Action = action,
        Name = code,
        Description = description
    };

    // ── GetAll tests ───────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsMappedRoles()
    {
        // Arrange
        var permission1 = CreatePermission(1, "objects.read", "objects", "read");
        var permission2 = CreatePermission(2, "objects.create", "objects", "create");

        var roles = new List<Role>
        {
            new RoleBuilder()
                .WithId(1)
                .WithCode("admin")
                .WithName("Администратор")
                .WithColor("#FF0000")
                .WithIsSystem(true)
                .WithPermissions(new List<Permission> { permission1, permission2 })
                .Build(),
            new RoleBuilder()
                .WithId(2)
                .WithCode("manager")
                .WithName("Руководитель")
                .WithColor("#00FF00")
                .WithIsSystem(false)
                .WithPermissions(new List<Permission> { permission1 })
                .Build()
        };

        _roleRepo.GetAll(TenantId).Returns(roles);

        // Act
        var result = await _sut.GetAll();

        // Assert
        result.Should().HaveCount(2);

        var adminRole = result.First(r => r.Name == "admin");
        adminRole.Id.Should().Be(1);
        adminRole.Label.Should().Be("Администратор");
        adminRole.Color.Should().Be("#FF0000");
        adminRole.IsSystem.Should().BeTrue();
        adminRole.Permissions.Should().HaveCount(2);
        adminRole.Permissions.Should().Contain("objects.read");
        adminRole.Permissions.Should().Contain("objects.create");

        var managerRole = result.First(r => r.Name == "manager");
        managerRole.Id.Should().Be(2);
        managerRole.Label.Should().Be("Руководитель");
        managerRole.IsSystem.Should().BeFalse();
        managerRole.Permissions.Should().HaveCount(1);
        managerRole.Permissions.Should().Contain("objects.read");
    }

    [Fact]
    public async Task GetAll_EmptyList_ReturnsEmptyList()
    {
        // Arrange
        _roleRepo.GetAll(TenantId).Returns(new List<Role>());

        // Act
        var result = await _sut.GetAll();

        // Assert
        result.Should().BeEmpty();
    }

    // ── GetById tests ──────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Found_ReturnsRole()
    {
        // Arrange
        var permission = CreatePermission(1, "objects.read", "objects", "read");

        var role = new RoleBuilder()
            .WithId(1)
            .WithCode("admin")
            .WithName("Администратор")
            .WithColor("#FF0000")
            .WithIsSystem(true)
            .WithPermissions(new List<Permission> { permission })
            .Build();

        _roleRepo.GetById(1, TenantId).Returns(role);

        // Act
        var result = await _sut.GetById(1);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Name.Should().Be("admin");
        result.Label.Should().Be("Администратор");
        result.Color.Should().Be("#FF0000");
        result.IsSystem.Should().BeTrue();
        result.Permissions.Should().HaveCount(1);
        result.Permissions.Should().Contain("objects.read");
    }

    [Fact]
    public async Task GetById_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _roleRepo.GetById(999, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.GetById(999);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── GetAllPermissions tests ────────────────────────────────────────────

    [Fact]
    public async Task GetAllPermissions_ReturnsPermissions()
    {
        // Arrange
        var permissions = new List<Permission>
        {
            CreatePermission(1, "objects.read", "objects", "read", "Просмотр объектов"),
            CreatePermission(2, "objects.create", "objects", "create", "Создание объектов"),
            CreatePermission(3, "contracts.read", "contracts", "read", "Просмотр договоров")
        };

        _roleRepo.GetAllPermissions().Returns(permissions);

        // Act
        var result = await _sut.GetAllPermissions();

        // Assert
        result.Should().HaveCount(3);

        var firstPerm = result.First(p => p.Code == "objects.read");
        firstPerm.Id.Should().Be(1);
        firstPerm.Resource.Should().Be("objects");
        firstPerm.Action.Should().Be("read");
        firstPerm.Description.Should().Be("Просмотр объектов");

        var contractPerm = result.First(p => p.Code == "contracts.read");
        contractPerm.Resource.Should().Be("contracts");
        contractPerm.Action.Should().Be("read");
    }

    // ── UpdatePermissions tests ────────────────────────────────────────────

    [Fact]
    public async Task UpdatePermissions_Valid_UpdatesAndReturnsRole()
    {
        // Arrange
        var role = new RoleBuilder()
            .WithId(1)
            .WithCode("admin")
            .WithName("Администратор")
            .Build();

        _roleRepo.GetById(1, TenantId).Returns(role);

        var permissionIds = new[] { 1, 2, 3 };

        // Act
        await _sut.UpdatePermissions(1, permissionIds);

        // Assert
        await _roleRepo.Received(1).SetPermissions(1, Arg.Is<int[]>(ids =>
            ids.Length == 3 && ids.Contains(1) && ids.Contains(2) && ids.Contains(3)), TenantId);
    }

    [Fact]
    public async Task UpdatePermissions_RoleNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _roleRepo.GetById(999, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.UpdatePermissions(999, new[] { 1, 2 });

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
        await _roleRepo.DidNotReceive().SetPermissions(Arg.Any<int>(), Arg.Any<int[]>(), Arg.Any<int>());
    }
}
