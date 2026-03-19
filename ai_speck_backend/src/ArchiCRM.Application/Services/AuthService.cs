using System.Security.Cryptography;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class AuthService : IAuthService
{
    private const int TenantId = 1;

    private readonly IAuthRepository _authRepo;
    private readonly IJwtTokenGenerator _jwtGenerator;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IAuthRepository authRepo, IJwtTokenGenerator jwtGenerator, IPasswordHasher passwordHasher)
    {
        _authRepo = authRepo;
        _jwtGenerator = jwtGenerator;
        _passwordHasher = passwordHasher;
    }

    public async Task<TokenResponse> Login(LoginDto dto)
    {
        var user = await _authRepo.GetByLogin(dto.Login, TenantId)
            ?? throw new EntityNotFoundException("Пользователь", dto.Login);

        if (!user.IsActive)
            throw new ForbiddenException("Пользователь деактивирован");

        if (!_passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new DomainException("Неверный логин или пароль", "INVALID_CREDENTIALS");

        await _authRepo.UpdateLastLogin(user.Id);

        var roles = user.Roles.Select(r => r.Code).ToArray();
        var permissions = user.Roles.SelectMany(r => r.Permissions).Select(p => p.Code).Distinct().ToArray();

        var (accessToken, expiresIn) = _jwtGenerator.GenerateAccessToken(user.Id, user.Login, roles, permissions);

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshExpires = DateTime.UtcNow.AddDays(7);
        await _authRepo.UpdateRefreshToken(user.Id, refreshToken, refreshExpires);

        // Build employee info if linked
        EmployeeInfo? employeeInfo = null;
        int? employeeId = null;
        var employee = await _authRepo.GetEmployeeByUserId(user.Id, TenantId);
        if (employee != null)
        {
            employeeId = employee.Id;
            string? positionName = null;
            if (employee.PositionId > 0)
                positionName = await _authRepo.GetPositionName(employee.PositionId, TenantId);

            employeeInfo = new EmployeeInfo
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                MiddleName = employee.MiddleName,
                Position = positionName,
                AvatarUrl = null
            };
        }

        return new TokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = expiresIn,
            User = new UserInfo
            {
                Id = user.Id,
                Login = user.Login,
                Email = user.Email,
                Roles = roles,
                EmployeeId = employeeId
            },
            Employee = employeeInfo
        };
    }

    public async Task<RefreshResponse> Refresh(string refreshToken)
    {
        var user = await _authRepo.GetByRefreshToken(refreshToken);

        if (user == null || user.RefreshTokenExpires < DateTime.UtcNow)
            throw new DomainException("Сессия истекла", "TOKEN_EXPIRED");

        var roles = user.Roles.Select(r => r.Code).ToArray();
        var permissions = user.Roles.SelectMany(r => r.Permissions).Select(p => p.Code).Distinct().ToArray();

        var (accessToken, _) = _jwtGenerator.GenerateAccessToken(user.Id, user.Login, roles, permissions);

        var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshExpires = DateTime.UtcNow.AddDays(7);
        await _authRepo.UpdateRefreshToken(user.Id, newRefreshToken, refreshExpires);

        return new RefreshResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken
        };
    }

    public async Task Logout(int userId)
    {
        await _authRepo.UpdateRefreshToken(userId, null, null);
    }

    public async Task<UserDetailDto> GetCurrentUser(int userId)
    {
        var user = await _authRepo.GetById(userId)
            ?? throw new EntityNotFoundException("Пользователь", userId);

        var employee = await _authRepo.GetEmployeeByUserId(userId, TenantId);

        return new UserDetailDto
        {
            Id = user.Id,
            Login = user.Login,
            Email = user.Email,
            EmployeeId = employee?.Id,
            Roles = user.Roles.Select(r => r.Code).ToArray(),
            Permissions = user.Roles.SelectMany(r => r.Permissions).Select(p => p.Code).Distinct().ToArray(),
            FullName = employee != null ? $"{employee.LastName} {employee.FirstName} {employee.MiddleName}".Trim() : null
        };
    }
}
