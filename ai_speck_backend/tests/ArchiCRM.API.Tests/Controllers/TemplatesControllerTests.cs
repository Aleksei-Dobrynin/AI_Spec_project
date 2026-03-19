using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Domain.Exceptions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class TemplatesControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TemplatesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // Class-level [RequirePermission("templates.read")] plus method-level permissions
        TestAuthHandler.Permissions = ["templates.read", "templates.create", "templates.update", "templates.delete"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/templates
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_Returns200WithPagedResponse()
    {
        // Arrange
        var paged = new PagedResponse<TemplateListDto>
        {
            Items =
            [
                new TemplateListDto
                {
                    Id = 1, Name = "Шаблон проектирования", Code = "TPR-001",
                    ContractTypeId = 1, ContractTypeName = "Проектирование",
                    GroupCount = 3, ItemCount = 10, DocCount = 5, PaymentScheduleCount = 2,
                    IsActive = true
                }
            ],
            Total = 1,
            Page = 1,
            PageSize = 20
        };

        _factory.MockTemplateService
            .GetList(Arg.Any<TemplateFilterDto>(), 1)
            .Returns(paged);

        // Act
        var response = await _client.GetAsync("/api/templates");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResponse<TemplateListDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal("Шаблон проектирования", result.Items[0].Name);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/templates/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_Returns200()
    {
        // Arrange
        var detail = new TemplateDetailDto
        {
            Id = 1, Name = "Шаблон проектирования", Code = "TPR-001",
            ContractTypeId = 1, Description = "Описание шаблона", IsActive = true,
            StageGroups = [new StageGroupDetailDto { Id = 1, Name = "Этап 1", SortOrder = 1, StageItems = [] }],
            PaymentSchedule = []
        };

        _factory.MockTemplateService
            .GetById(1, 1)
            .Returns(detail);

        // Act
        var response = await _client.GetAsync("/api/templates/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<TemplateDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Single(result.StageGroups);
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        // Arrange
        _factory.MockTemplateService
            .GetById(999, 1)
            .ThrowsAsync(new EntityNotFoundException("Template", 999));

        // Act
        var response = await _client.GetAsync("/api/templates/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/templates
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_Returns201()
    {
        // Arrange
        TestAuthHandler.UserId = 1;

        var created = new TemplateDetailDto
        {
            Id = 50, Name = "New Template", Code = "NT-001",
            ContractTypeId = 2, IsActive = true,
            StageGroups = [], PaymentSchedule = []
        };

        _factory.MockTemplateService
            .Create(Arg.Any<TemplateSaveDto>(), 1, 1)
            .Returns(created);

        var body = new TemplateSaveDto
        {
            Name = "New Template", Code = "NT-001", ContractTypeId = 2,
            Description = "Desc", StageGroups = [], PaymentSchedule = []
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/templates", body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/templates/50", response.Headers.Location?.ToString() ?? "");
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/templates/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        // Arrange
        TestAuthHandler.UserId = 1;

        var updated = new TemplateDetailDto
        {
            Id = 1, Name = "Updated Template", Code = "TPR-001",
            ContractTypeId = 1, IsActive = true,
            StageGroups = [], PaymentSchedule = []
        };

        _factory.MockTemplateService
            .Update(1, Arg.Any<TemplateSaveDto>(), 1, 1)
            .Returns(updated);

        var body = new TemplateSaveDto
        {
            Name = "Updated Template", Code = "TPR-001", ContractTypeId = 1,
            Description = "Updated", StageGroups = [], PaymentSchedule = []
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/templates/1", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // DELETE /api/templates/{id}
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        // Act
        var response = await _client.DeleteAsync("/api/templates/5");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockTemplateService.Received(1).Delete(5, 1);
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
        var response = await _client.GetAsync("/api/templates");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetList_NoPermission_Returns403()
    {
        // Arrange — class-level requires "templates.read"
        TestAuthHandler.Permissions = ["users.read"];

        // Act
        var response = await _client.GetAsync("/api/templates");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_NoPermission_Returns403()
    {
        // Arrange — has templates.read but not templates.create
        TestAuthHandler.Permissions = ["templates.read"];

        var body = new TemplateSaveDto
        {
            Name = "Test", Code = "T", ContractTypeId = 1,
            StageGroups = [], PaymentSchedule = []
        };

        var content = new StringContent(
            JsonSerializer.Serialize(body),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/templates", content);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
