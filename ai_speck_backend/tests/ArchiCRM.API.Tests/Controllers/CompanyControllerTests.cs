using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Organization;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class CompanyControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CompanyControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // CompanyController uses "employees.read" and "employees.update" permissions
        TestAuthHandler.Permissions = ["employees.read", "employees.update"];
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/company
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Get_Returns200WithCompanyDetail()
    {
        // Arrange
        var company = new CompanyDetailDto
        {
            Id = 1,
            Name = "ArchCRM Inc",
            ShortName = "ArchCRM",
            Inn = "123456789",
            Phone = "+996555000000",
            BankAccounts = [new BankAccountDto { Id = 1, BankName = "Optima", BankAccount = "1234", IsPrimary = true, IsActive = true }]
        };

        _factory.MockCompanyService
            .Get(1)
            .Returns(company);

        // Act
        var response = await _client.GetAsync("/api/company");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CompanyDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal("ArchCRM Inc", result.Name);
        Assert.Single(result.BankAccounts);
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/company
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        // Arrange
        TestAuthHandler.UserId = 5;

        var updated = new CompanyDetailDto { Id = 1, Name = "Updated Name", BankAccounts = [] };

        _factory.MockCompanyService
            .Update(Arg.Any<CompanyUpdateDto>(), 1, 5)
            .Returns(updated);

        var body = new CompanyUpdateDto { Name = "Updated Name", BankAccounts = [] };

        // Act
        var response = await _client.PutAsJsonAsync("/api/company", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CompanyDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/company/logo
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UploadLogo_ValidImage_Returns200WithUrl()
    {
        // Arrange
        TestAuthHandler.UserId = 3;

        _factory.MockCompanyService
            .UploadLogo(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), 1, 3)
            .Returns("/uploads/logo.png");

        using var content = new MultipartFormDataContent();
        var fileBytes = new byte[100]; // small enough (< 2 MB)
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "logo.png");

        // Act
        var response = await _client.PostAsync("/api/company/logo", content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOpts);
        Assert.Equal("/uploads/logo.png", json.GetProperty("logoUrl").GetString());
    }

    [Fact]
    public async Task UploadLogo_FileTooLarge_Returns400()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileBytes = new byte[3 * 1024 * 1024]; // 3 MB > 2 MB limit
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "big.png");

        // Act
        var response = await _client.PostAsync("/api/company/logo", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_NoPermission_Returns403()
    {
        // Arrange — only have unrelated permissions
        TestAuthHandler.Permissions = ["users.read"];

        // Act
        var response = await _client.GetAsync("/api/company");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
