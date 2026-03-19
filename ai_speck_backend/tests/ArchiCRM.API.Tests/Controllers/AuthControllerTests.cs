using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Domain.Exceptions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class AuthControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
    }

    public void Dispose() => _client.Dispose();

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/auth/login
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_Returns200WithTokens()
    {
        // Arrange
        var expected = new TokenResponse
        {
            AccessToken = "jwt-access-token",
            RefreshToken = "jwt-refresh-token",
            ExpiresIn = 3600,
            User = new UserInfo { Id = 1, Login = "admin", Roles = ["admin"] }
        };

        _factory.MockAuthService
            .Login(Arg.Any<LoginDto>())
            .Returns(expected);

        var body = new LoginDto { Login = "admin", Password = "password" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal("jwt-access-token", result.AccessToken);
        Assert.Equal("jwt-refresh-token", result.RefreshToken);
        Assert.Equal(3600, result.ExpiresIn);
        Assert.NotNull(result.User);
        Assert.Equal("admin", result.User.Login);
    }

    [Fact]
    public async Task Login_InvalidCredentials_Returns401()
    {
        // Arrange
        _factory.MockAuthService
            .Login(Arg.Any<LoginDto>())
            .ThrowsAsync(new DomainException("Неверный логин или пароль", "INVALID_CREDENTIALS"));

        var body = new LoginDto { Login = "admin", Password = "wrong" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", body);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_IsAnonymousEndpoint_DoesNotRequireAuth()
    {
        // Arrange — turn off authentication
        TestAuthHandler.IsAuthenticated = false;

        var expected = new TokenResponse
        {
            AccessToken = "token",
            RefreshToken = "refresh",
            ExpiresIn = 3600,
            User = new UserInfo { Id = 1, Login = "user1", Roles = [] }
        };

        _factory.MockAuthService
            .Login(Arg.Any<LoginDto>())
            .Returns(expected);

        var body = new LoginDto { Login = "user1", Password = "pass" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", body);

        // Assert — should still succeed because [AllowAnonymous]
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/auth/refresh
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Refresh_ValidToken_Returns200()
    {
        // Arrange
        var expected = new RefreshResponse
        {
            AccessToken = "new-access",
            RefreshToken = "new-refresh"
        };

        _factory.MockAuthService
            .Refresh(Arg.Any<string>())
            .Returns(expected);

        var body = new RefreshTokenDto { RefreshToken = "old-refresh" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/refresh", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<RefreshResponse>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal("new-access", result.AccessToken);
        Assert.Equal("new-refresh", result.RefreshToken);
    }

    [Fact]
    public async Task Refresh_ExpiredToken_Returns401()
    {
        // Arrange
        _factory.MockAuthService
            .Refresh(Arg.Any<string>())
            .ThrowsAsync(new DomainException("Токен истёк", "TOKEN_EXPIRED"));

        var body = new RefreshTokenDto { RefreshToken = "expired" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/refresh", body);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // POST /api/auth/logout
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Logout_Authenticated_Returns204()
    {
        // Arrange
        TestAuthHandler.UserId = 42;

        // Act
        var response = await _client.PostAsync("/api/auth/logout", null);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockAuthService.Received(1).Logout(42);
    }

    [Fact]
    public async Task Logout_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.PostAsync("/api/auth/logout", null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GET /api/auth/me
    // ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Me_Authenticated_Returns200WithUserDetail()
    {
        // Arrange
        TestAuthHandler.UserId = 7;

        var expected = new UserDetailDto
        {
            Id = 7,
            Login = "testuser",
            Email = "test@example.com",
            Roles = ["admin"],
            Permissions = ["users.read", "users.create"]
        };

        _factory.MockAuthService
            .GetCurrentUser(7)
            .Returns(expected);

        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<UserDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(7, result.Id);
        Assert.Equal("testuser", result.Login);
    }

    [Fact]
    public async Task Me_NotAuthenticated_Returns401()
    {
        // Arrange
        TestAuthHandler.IsAuthenticated = false;

        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
