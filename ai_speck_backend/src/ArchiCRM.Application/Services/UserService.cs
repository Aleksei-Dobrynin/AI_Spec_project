using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class UserService : IUserService
{
    private const int TenantId = 1;

    private readonly IUserRepository _userRepo;
    private readonly IAuthRepository _authRepo;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepo, IAuthRepository authRepo, IPasswordHasher passwordHasher)
    {
        _userRepo = userRepo;
        _authRepo = authRepo;
        _passwordHasher = passwordHasher;
    }

    public async Task<PagedResponse<UserListDto>> GetList(PagedRequest request)
    {
        return await _userRepo.GetList(request, TenantId);
    }

    public async Task<UserDetailDto> GetById(int id)
    {
        var user = await _authRepo.GetById(id)
            ?? throw new EntityNotFoundException("Пользователь", id);

        var employee = await _authRepo.GetEmployeeByUserId(id, TenantId);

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

    public async Task<UserDetailDto> Create(UserCreateDto dto)
    {
        if (await _userRepo.LoginExists(dto.Login, null, TenantId))
            throw new DomainException("Логин уже занят", "LOGIN_EXISTS");

        var hash = _passwordHasher.Hash(dto.Password);
        var id = await _userRepo.Create(dto.Login, dto.Email, hash, dto.IsActive, TenantId);

        if (dto.Roles.Length > 0)
        {
            var rolePairs = await _userRepo.GetRolesByCodes(dto.Roles, TenantId);
            var roleIds = rolePairs.Select(r => r.Id).ToArray();
            await _userRepo.SetRoles(id, roleIds, TenantId);
        }

        if (dto.EmployeeId.HasValue)
            await _userRepo.BindEmployee(dto.EmployeeId.Value, id, TenantId);

        return await GetById(id);
    }

    public async Task<UserDetailDto> Update(int id, UserUpdateDto dto)
    {
        _ = await _authRepo.GetById(id)
            ?? throw new EntityNotFoundException("Пользователь", id);

        if (dto.Login != null && await _userRepo.LoginExists(dto.Login, id, TenantId))
            throw new DomainException("Логин уже занят", "LOGIN_EXISTS");

        await _userRepo.Update(id, dto.Login, dto.Email, dto.IsActive);

        if (dto.EmployeeId.HasValue)
            await _userRepo.BindEmployee(dto.EmployeeId.Value, id, TenantId);

        if (dto.Roles != null)
        {
            var rolePairs = await _userRepo.GetRolesByCodes(dto.Roles, TenantId);
            var roleIds = rolePairs.Select(r => r.Id).ToArray();
            await _userRepo.SetRoles(id, roleIds, TenantId);
        }

        return await GetById(id);
    }

    public async Task Delete(int id)
    {
        await _userRepo.Deactivate(id);
    }

    public async Task<bool> CheckLoginExists(string login, int? excludeUserId)
    {
        return await _userRepo.LoginExists(login, excludeUserId, TenantId);
    }
}
