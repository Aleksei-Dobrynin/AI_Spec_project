using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Organization;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class DepartmentsControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DepartmentsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        TestAuthHandler.Permissions = ["employees.read", "employees.create", "employees.update", "employees.delete"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/departments/tree
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTree_Returns200WithTreeNodes()
    {
        // Arrange
        var tree = new List<DepartmentNodeDto>
        {
            new()
            {
                Id = 1, Name = "Head Office", Code = "HO", EmployeeCount = 5,
                Children = [new DepartmentNodeDto { Id = 2, Name = "IT", Code = "IT", ParentId = 1, EmployeeCount = 3, Children = [] }]
            }
        };

        _factory.MockDepartmentService
            .GetTree(1)
            .Returns(tree);

        // Act
        var response = await _client.GetAsync("/api/departments/tree");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<List<DepartmentNodeDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Single(result[0].Children);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/departments (flat list — no RequirePermission, just [Authorize])
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetFlatList_Returns200()
    {
        // Arrange
        var flat = new List<DepartmentFlatDto>
        {
            new() { Id = 1, Name = "Head Office", Code = "HO" },
            new() { Id = 2, Name = "IT", Code = "IT", ParentId = 1 }
        };

        _factory.MockDepartmentService
            .GetFlatList(1)
            .Returns(flat);

        // Act
        var response = await _client.GetAsync("/api/departments");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<List<DepartmentFlatDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/departments
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_Returns201()
    {
        // Arrange
        TestAuthHandler.UserId = 3;

        var created = new DepartmentFlatDto { Id = 10, Name = "New Dept", Code = "ND" };

        _factory.MockDepartmentService
            .Create(Arg.Any<DepartmentCreateDto>(), 1, 3)
            .Returns(created);

        var body = new DepartmentCreateDto { Name = "New Dept", Code = "ND" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/departments", body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<DepartmentFlatDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(10, result.Id);
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/departments/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        // Arrange
        TestAuthHandler.UserId = 3;

        var updated = new DepartmentFlatDto { Id = 2, Name = "Renamed IT", Code = "RIT" };

        _factory.MockDepartmentService
            .Update(2, Arg.Any<DepartmentUpdateDto>(), 1, 3)
            .Returns(updated);

        var body = new DepartmentUpdateDto { Name = "Renamed IT", Code = "RIT" };

        // Act
        var response = await _client.PutAsJsonAsync("/api/departments/2", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // DELETE /api/departments/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        // Act
        var response = await _client.DeleteAsync("/api/departments/5");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockDepartmentService.Received(1).Delete(5, 1);
    }

    // ────────────────────────────────────────────────────────────────────────
    // Auth & Permission checks
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTree_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/departments/tree");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetTree_NoPermission_Returns403()
    {
        // Arrange — GetTree requires "employees.read"
        TestAuthHandler.Permissions = ["users.read"];

        // Act
        var response = await _client.GetAsync("/api/departments/tree");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_NoPermission_Returns403()
    {
        // Arrange — Create requires "employees.create"
        TestAuthHandler.Permissions = ["employees.read"];

        var content = new StringContent(
            JsonSerializer.Serialize(new DepartmentCreateDto { Name = "Test" }),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/departments", content);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
