using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class UsersControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public UsersControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // UsersController requires "users.read" at class level
        TestAuthHandler.Permissions = ["users.read", "users.create", "users.update", "users.delete"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/users
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_Returns200WithPagedResponse()
    {
        // Arrange
        var paged = new PagedResponse<UserListDto>
        {
            Items = [new UserListDto { Id = 1, Login = "admin", IsActive = true, Roles = ["admin"] }],
            Total = 1,
            Page = 1,
            PageSize = 20
        };

        _factory.MockUserService
            .GetList(Arg.Any<PagedRequest>())
            .Returns(paged);

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResponse<UserListDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal(1, result.Total);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/users/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_Returns200()
    {
        // Arrange
        var user = new UserDetailDto { Id = 5, Login = "manager", Email = "m@test.com", Roles = ["manager"], Permissions = ["users.read"] };

        _factory.MockUserService
            .GetById(5)
            .Returns(user);

        // Act
        var response = await _client.GetAsync("/api/users/5");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<UserDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(5, result.Id);
        Assert.Equal("manager", result.Login);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/users/check-login
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CheckLogin_ReturnsExistsFlag()
    {
        // Arrange
        _factory.MockUserService
            .CheckLoginExists("admin", null)
            .Returns(true);

        // Act
        var response = await _client.GetAsync("/api/users/check-login?login=admin");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOpts);
        Assert.True(json.GetProperty("exists").GetBoolean());
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/users
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_Returns201()
    {
        // Arrange
        var created = new UserDetailDto { Id = 10, Login = "newuser", Roles = ["manager"], Permissions = [] };

        _factory.MockUserService
            .Create(Arg.Any<UserCreateDto>())
            .Returns(created);

        var body = new UserCreateDto { Login = "newuser", Password = "Str0ng!", Roles = ["manager"] };

        // Act
        var response = await _client.PostAsJsonAsync("/api/users", body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/users/10", response.Headers.Location?.ToString() ?? "");

        var result = await response.Content.ReadFromJsonAsync<UserDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(10, result.Id);
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/users/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        // Arrange
        var updated = new UserDetailDto { Id = 5, Login = "updated", Roles = ["admin"], Permissions = [] };

        _factory.MockUserService
            .Update(5, Arg.Any<UserUpdateDto>())
            .Returns(updated);

        var body = new UserUpdateDto { Login = "updated", IsActive = true };

        // Act
        var response = await _client.PutAsJsonAsync("/api/users/5", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // DELETE /api/users/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        // Act
        var response = await _client.DeleteAsync("/api/users/5");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockUserService.Received(1).Delete(5);
    }

    // ────────────────────────────────────────────────────────────────────────
    // Auth & Permission checks
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetList_NoPermission_Returns403()
    {
        // Arrange — authenticated but without the required "users.read" permission
        TestAuthHandler.Permissions = ["employees.read"];

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
