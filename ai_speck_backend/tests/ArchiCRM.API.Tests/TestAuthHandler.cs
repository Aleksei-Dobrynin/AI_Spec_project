using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ArchiCRM.API.Tests;

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "TestScheme";

    /// <summary>User ID placed into the "sub" claim.</summary>
    public static int UserId { get; set; } = 1;

    /// <summary>Role codes added as ClaimTypes.Role claims.</summary>
    public static string[] Roles { get; set; } = ["admin"];

    /// <summary>Permission codes added as "permission" claims (e.g. "users.read", "users.create").</summary>
    public static string[] Permissions { get; set; } = ["users.*"];

    /// <summary>When false, HandleAuthenticateAsync returns Fail and the pipeline will produce 401.</summary>
    public static bool IsAuthenticated { get; set; } = true;

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    /// <summary>
    /// Call this at the beginning of each test (or in the fixture constructor) to
    /// reset the static state so tests do not leak configuration into each other.
    /// </summary>
    public static void Reset()
    {
        UserId = 1;
        Roles = ["admin"];
        Permissions = ["users.*"];
        IsAuthenticated = true;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!IsAuthenticated)
            return Task.FromResult(AuthenticateResult.Fail("Not authenticated"));

        var claims = new List<Claim>
        {
            new("sub", UserId.ToString()),
            new("name", "testuser"),
            new(ClaimTypes.Name, "testuser"),
        };

        foreach (var role in Roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        foreach (var perm in Permissions)
            claims.Add(new Claim("permission", perm));

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
