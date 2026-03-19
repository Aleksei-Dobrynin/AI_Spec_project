using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class ReferencesControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ReferencesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // Create/Update/Delete on refs requires "users.update"
        TestAuthHandler.Permissions = ["users.read", "users.update"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/refs/{tableName}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Returns200WithList()
    {
        // Arrange
        var data = new List<Dictionary<string, object?>>
        {
            new() { ["id"] = 1, ["name"] = "Проектирование", ["is_active"] = true },
            new() { ["id"] = 2, ["name"] = "Строительство", ["is_active"] = true }
        };

        _factory.MockReferenceService
            .GetAll("org_ref_employee_position")
            .Returns(data);

        // Act
        var response = await _client.GetAsync("/api/refs/org_ref_employee_position");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("Проектирование", json);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/refs/{tableName}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidData_ReturnsCreated()
    {
        // Arrange
        _factory.MockReferenceService
            .Create("org_ref_employee_position", Arg.Any<Dictionary<string, object?>>())
            .Returns(42);

        var body = new Dictionary<string, object?> { ["name"] = "Новая должность", ["is_active"] = true };

        // Act
        var response = await _client.PostAsJsonAsync("/api/refs/org_ref_employee_position", body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOpts);
        Assert.Equal(42, json.GetProperty("id").GetInt32());
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/refs/{tableName}/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidData_Returns200()
    {
        // Arrange
        var body = new Dictionary<string, object?> { ["name"] = "Обновлённая должность" };

        // Act
        var response = await _client.PutAsJsonAsync("/api/refs/org_ref_employee_position/5", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.MockReferenceService.Received(1).Update("org_ref_employee_position", 5, Arg.Any<Dictionary<string, object?>>());
    }

    // ────────────────────────────────────────────────────────────────────────
    // DELETE /api/refs/{tableName}/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        // Act
        var response = await _client.DeleteAsync("/api/refs/org_ref_employee_position/5");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockReferenceService.Received(1).Delete("org_ref_employee_position", 5);
    }

    // ────────────────────────────────────────────────────────────────────────
    // Auth & Permission checks
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/refs/org_ref_employee_position");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_NoPermission_Returns403()
    {
        // Arrange — no "users.update" permission
        TestAuthHandler.Permissions = ["users.read"];

        var content = new StringContent(
            JsonSerializer.Serialize(new Dictionary<string, object?> { ["name"] = "Test" }),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/refs/org_ref_employee_position", content);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
