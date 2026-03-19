using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Auth;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class RolesControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public RolesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // RolesController is [Authorize] but only UpdatePermissions requires "users.update"
        TestAuthHandler.Permissions = ["users.read", "users.update"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/roles
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Returns200WithRolesList()
    {
        // Arrange
        var roles = new List<RoleDto>
        {
            new() { Id = 1, Name = "admin", Label = "Администратор", IsSystem = true, Permissions = ["users.read"] },
            new() { Id = 2, Name = "manager", Label = "Менеджер", IsSystem = false, Permissions = [] }
        };

        _factory.MockRoleService.GetAll().Returns(roles);

        // Act
        var response = await _client.GetAsync("/api/roles");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<List<RoleDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/roles/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_Returns200()
    {
        // Arrange
        var role = new RoleDto { Id = 1, Name = "admin", Label = "Администратор", IsSystem = true, Permissions = ["users.read"] };

        _factory.MockRoleService.GetById(1).Returns(role);

        // Act
        var response = await _client.GetAsync("/api/roles/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<RoleDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal("admin", result.Name);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/roles/permissions
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllPermissions_Returns200()
    {
        // Arrange
        var perms = new List<PermissionDto>
        {
            new() { Id = 1, Code = "users.read", Resource = "users", Action = "read" },
            new() { Id = 2, Code = "users.create", Resource = "users", Action = "create" }
        };

        _factory.MockRoleService.GetAllPermissions().Returns(perms);

        // Act
        var response = await _client.GetAsync("/api/roles/permissions");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<List<PermissionDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/roles/{id}/permissions
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdatePermissions_ValidDto_Returns200()
    {
        // Arrange
        var updatedRole = new RoleDto { Id = 2, Name = "manager", Label = "Менеджер", IsSystem = false, Permissions = ["users.read", "users.create"] };

        _factory.MockRoleService.GetById(2).Returns(updatedRole);

        var body = new RolePermissionsUpdateDto { PermissionIds = [1, 2] };

        // Act
        var response = await _client.PutAsJsonAsync("/api/roles/2/permissions", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.MockRoleService.Received(1).UpdatePermissions(2, Arg.Is<int[]>(x => x.Length == 2));
    }

    [Fact]
    public async Task UpdatePermissions_NoPermission_Returns403()
    {
        // Arrange — no "users.update" permission
        TestAuthHandler.Permissions = ["users.read"];

        var content = new StringContent(
            JsonSerializer.Serialize(new RolePermissionsUpdateDto { PermissionIds = [1] }),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync("/api/roles/2/permissions", content);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/roles");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
