using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Application.Validators;
using ArchiCRM.Infrastructure.Auth;
using ArchiCRM.Infrastructure.ExternalServices;
using ArchiCRM.Infrastructure.Persistence;
using ArchiCRM.Infrastructure.Persistence.Repositories;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiCRM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Persistence
        services.AddSingleton<IDapperContext, DapperContext>();

        // Repositories
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IReferenceRepository, ReferenceRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();
        services.AddScoped<ICptyOrganizationRepository, CptyOrganizationRepository>();
        services.AddScoped<ICptyPersonRepository, CptyPersonRepository>();

        // Auth
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IReferenceService, ReferenceService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ITemplateService, TemplateService>();
        services.AddScoped<ICptyOrganizationService, CptyOrganizationService>();
        services.AddScoped<ICptyPersonService, CptyPersonService>();

        // Validators
        services.AddScoped<IValidator<TemplateSaveDto>, TemplateSaveValidator>();

        return services;
    }
}
