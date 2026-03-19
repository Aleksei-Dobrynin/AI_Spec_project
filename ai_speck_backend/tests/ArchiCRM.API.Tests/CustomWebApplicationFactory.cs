using ArchiCRM.Application.Interfaces;
using ArchiCRM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace ArchiCRM.API.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // ── Mock services (Application layer) ──────────────────────────────────
    public IAuthService MockAuthService { get; } = Substitute.For<IAuthService>();
    public IUserService MockUserService { get; } = Substitute.For<IUserService>();
    public IRoleService MockRoleService { get; } = Substitute.For<IRoleService>();
    public ICompanyService MockCompanyService { get; } = Substitute.For<ICompanyService>();
    public IDepartmentService MockDepartmentService { get; } = Substitute.For<IDepartmentService>();
    public IEmployeeService MockEmployeeService { get; } = Substitute.For<IEmployeeService>();
    public IReferenceService MockReferenceService { get; } = Substitute.For<IReferenceService>();
    public IProfileService MockProfileService { get; } = Substitute.For<IProfileService>();
    public ITemplateService MockTemplateService { get; } = Substitute.For<ITemplateService>();
    public IAuditService MockAuditService { get; } = Substitute.For<IAuditService>();
    public ICptyOrganizationService MockCptyOrganizationService { get; } = Substitute.For<ICptyOrganizationService>();
    public ICptyPersonService MockCptyPersonService { get; } = Substitute.For<ICptyPersonService>();

    // ── Mock infrastructure services ───────────────────────────────────────
    public IFileStorageService MockFileStorageService { get; } = Substitute.For<IFileStorageService>();
    public IJwtTokenGenerator MockJwtTokenGenerator { get; } = Substitute.For<IJwtTokenGenerator>();
    public IPasswordHasher MockPasswordHasher { get; } = Substitute.For<IPasswordHasher>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Remove the real DapperContext so we never try to connect to PostgreSQL.
            services.RemoveAll<IDapperContext>();

            // Replace all application-level services with NSubstitute mocks.
            services.RemoveAll<IAuthService>();
            services.AddSingleton(MockAuthService);

            services.RemoveAll<IUserService>();
            services.AddSingleton(MockUserService);

            services.RemoveAll<IRoleService>();
            services.AddSingleton(MockRoleService);

            services.RemoveAll<ICompanyService>();
            services.AddSingleton(MockCompanyService);

            services.RemoveAll<IDepartmentService>();
            services.AddSingleton(MockDepartmentService);

            services.RemoveAll<IEmployeeService>();
            services.AddSingleton(MockEmployeeService);

            services.RemoveAll<IReferenceService>();
            services.AddSingleton(MockReferenceService);

            services.RemoveAll<IProfileService>();
            services.AddSingleton(MockProfileService);

            services.RemoveAll<ITemplateService>();
            services.AddSingleton(MockTemplateService);

            services.RemoveAll<IAuditService>();
            services.AddSingleton(MockAuditService);

            services.RemoveAll<ICptyOrganizationService>();
            services.AddSingleton(MockCptyOrganizationService);

            services.RemoveAll<ICptyPersonService>();
            services.AddSingleton(MockCptyPersonService);

            services.RemoveAll<IFileStorageService>();
            services.AddSingleton(MockFileStorageService);

            services.RemoveAll<IJwtTokenGenerator>();
            services.AddSingleton(MockJwtTokenGenerator);

            services.RemoveAll<IPasswordHasher>();
            services.AddSingleton(MockPasswordHasher);

            // Replace JWT Bearer authentication with a test scheme.
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                TestAuthHandler.SchemeName, _ => { });
        });

        builder.UseEnvironment("Testing");
    }
}
