using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class AuditControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuditControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // AuditController requires "users.read" permission at class level
        TestAuthHandler.Permissions = ["users.read"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/audit
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_Returns200WithPagedResponse()
    {
        // Arrange
        var paged = new PagedResponse<AuditEntryDto>
        {
            Items =
            [
                new AuditEntryDto
                {
                    Id = 1, UserId = 1, UserLogin = "admin", Action = "create",
                    EntityTable = "users", EntityId = 10,
                    CreatedAt = new DateTime(2026, 1, 15, 10, 30, 0)
                }
            ],
            Total = 1,
            Page = 1,
            PageSize = 20
        };

        _factory.MockAuditService
            .GetList(Arg.Any<AuditFilterDto>())
            .Returns(paged);

        // Act
        var response = await _client.GetAsync("/api/audit");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResponse<AuditEntryDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal("create", result.Items[0].Action);
    }

    [Fact]
    public async Task GetList_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/audit");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetList_NoPermission_Returns403()
    {
        // Arrange — no "users.read" permission
        TestAuthHandler.Permissions = ["employees.read"];

        // Act
        var response = await _client.GetAsync("/api/audit");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
