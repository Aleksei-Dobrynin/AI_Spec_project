using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class EmployeesControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public EmployeesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // Class-level [RequirePermission("employees.read")] plus method-level permissions
        TestAuthHandler.Permissions = ["employees.read", "employees.create", "employees.update", "employees.delete"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/employees
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_Returns200WithPagedResponse()
    {
        // Arrange
        var paged = new PagedResponse<EmployeeListDto>
        {
            Items =
            [
                new EmployeeListDto
                {
                    Id = 1, FirstName = "Ivan", LastName = "Petrov", Position = "Developer",
                    IsActive = true, HireDate = new DateTime(2023, 1, 15), Specializations = []
                }
            ],
            Total = 1,
            Page = 1,
            PageSize = 20
        };

        _factory.MockEmployeeService
            .GetList(Arg.Any<EmployeeFilterDto>(), 1)
            .Returns(paged);

        // Act
        var response = await _client.GetAsync("/api/employees");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResponse<EmployeeListDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result.Items);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/employees/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_Returns200()
    {
        // Arrange
        var emp = new EmployeeDetailDto
        {
            Id = 5, FirstName = "Maria", LastName = "Ivanova", PositionId = 2,
            Position = "Architect", IsActive = true, HireDate = new DateTime(2022, 3, 10),
            Specializations = []
        };

        _factory.MockEmployeeService
            .GetById(5, 1)
            .Returns(emp);

        // Act
        var response = await _client.GetAsync("/api/employees/5");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<EmployeeDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(5, result.Id);
        Assert.Equal("Architect", result.Position);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/employees
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_Returns201()
    {
        // Arrange
        TestAuthHandler.UserId = 1;

        var created = new EmployeeDetailDto
        {
            Id = 20, FirstName = "New", LastName = "Employee", PositionId = 1,
            Position = "Intern", IsActive = true, HireDate = DateTime.Today,
            Specializations = []
        };

        _factory.MockEmployeeService
            .Create(Arg.Any<EmployeeCreateDto>(), 1, 1)
            .Returns(created);

        var body = new EmployeeCreateDto
        {
            FirstName = "New", LastName = "Employee", PositionId = 1,
            HireDate = DateTime.Today, Specializations = []
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/employees", body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/employees/20", response.Headers.Location?.ToString() ?? "");
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/employees/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        // Arrange
        TestAuthHandler.UserId = 1;

        var updated = new EmployeeDetailDto
        {
            Id = 5, FirstName = "Maria", LastName = "Sidorova", PositionId = 2,
            Position = "Senior Architect", IsActive = true, HireDate = new DateTime(2022, 3, 10),
            Specializations = []
        };

        _factory.MockEmployeeService
            .Update(5, Arg.Any<EmployeeUpdateDto>(), 1, 1)
            .Returns(updated);

        var body = new EmployeeUpdateDto
        {
            FirstName = "Maria", LastName = "Sidorova", PositionId = 2,
            HireDate = new DateTime(2022, 3, 10), Specializations = []
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/employees/5", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // DELETE /api/employees/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        // Act
        var response = await _client.DeleteAsync("/api/employees/5");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockEmployeeService.Received(1).Delete(5, 1);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/employees/lookup
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Lookup_Returns200WithList()
    {
        // Arrange
        var lookups = new List<EmployeeLookupDto>
        {
            new() { Id = 1, Label = "Petrov Ivan", Position = "Developer" },
            new() { Id = 2, Label = "Ivanova Maria", Position = "Architect" }
        };

        _factory.MockEmployeeService
            .GetLookup(null, false, 1)
            .Returns(lookups);

        // Act
        var response = await _client.GetAsync("/api/employees/lookup");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<List<EmployeeLookupDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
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
        var response = await _client.GetAsync("/api/employees");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetList_NoPermission_Returns403()
    {
        // Arrange — class-level requires "employees.read"
        TestAuthHandler.Permissions = ["users.read"];

        // Act
        var response = await _client.GetAsync("/api/employees");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
