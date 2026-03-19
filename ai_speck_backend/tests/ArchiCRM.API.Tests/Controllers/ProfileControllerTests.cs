using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Profile;
using NSubstitute;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class ProfileControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ProfileControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        // ProfileController is [Authorize] only, no specific permissions on methods
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/profile
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetProfile_Authenticated_Returns200()
    {
        // Arrange
        TestAuthHandler.UserId = 7;

        var profile = new EmployeeProfileDto
        {
            UserId = 7,
            Login = "testuser",
            FullName = "Test User",
            Email = "test@example.com",
            Phone = "+996555111222",
            Department = "IT",
            Position = "Developer",
            Roles = ["admin"],
            Specializations = ["Architecture"]
        };

        _factory.MockProfileService
            .GetProfile(7)
            .Returns(profile);

        // Act
        var response = await _client.GetAsync("/api/profile");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<EmployeeProfileDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(7, result.UserId);
        Assert.Equal("Test User", result.FullName);
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/profile
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateProfile_ValidDto_Returns200()
    {
        // Arrange
        TestAuthHandler.UserId = 7;

        var updated = new EmployeeProfileDto
        {
            UserId = 7,
            Login = "testuser",
            Phone = "+996555999888",
            Email = "new@example.com",
            Roles = ["admin"],
            Specializations = []
        };

        _factory.MockProfileService
            .UpdateProfile(7, Arg.Any<ProfileUpdateDto>())
            .Returns(updated);

        var body = new ProfileUpdateDto { Phone = "+996555999888", Email = "new@example.com" };

        // Act
        var response = await _client.PutAsJsonAsync("/api/profile", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<EmployeeProfileDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal("new@example.com", result.Email);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/profile/avatar
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UploadAvatar_ValidFile_Returns200WithUrl()
    {
        // Arrange
        TestAuthHandler.UserId = 7;

        _factory.MockProfileService
            .UploadAvatar(7, Arg.Any<Stream>(), Arg.Any<string>())
            .Returns("/uploads/avatars/7.png");

        using var content = new MultipartFormDataContent();
        var fileBytes = new byte[200];
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "avatar.png");

        // Act
        var response = await _client.PostAsync("/api/profile/avatar", content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOpts);
        Assert.Equal("/uploads/avatars/7.png", json.GetProperty("avatarUrl").GetString());
    }

    [Fact]
    public async Task UploadAvatar_FileTooLarge_Returns400()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileBytes = new byte[6 * 1024 * 1024]; // 6 MB > 5 MB limit
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "big.png");

        // Act
        var response = await _client.PostAsync("/api/profile/avatar", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // PUT /api/profile/password
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ChangePassword_ValidDto_Returns204()
    {
        // Arrange
        TestAuthHandler.UserId = 7;

        var body = new ChangePasswordDto
        {
            CurrentPassword = "oldPass123",
            NewPassword = "newPass456",
            ConfirmPassword = "newPass456"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/profile/password", body);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockProfileService.Received(1).ChangePassword(7, Arg.Any<ChangePasswordDto>());
    }

    // ────────────────────────────────────────────────────────────────────────
    // Auth check
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetProfile_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/profile");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
