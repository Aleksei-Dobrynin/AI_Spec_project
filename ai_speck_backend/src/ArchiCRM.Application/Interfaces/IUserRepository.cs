using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Application.Interfaces;

public interface IUserRepository
{
    Task<PagedResponse<UserListDto>> GetList(PagedRequest request, int tenantId);
    Task<UserAccount?> GetById(int id);
    Task<int> Create(string login, string? email, string passwordHash, bool isActive, int tenantId);
    Task Update(int id, string? login, string? email, bool? isActive);
    Task BindEmployee(int employeeId, int? userId, int tenantId);
    Task UnbindEmployee(int userId, int tenantId);
    Task SetRoles(int userId, int[] roleIds, int tenantId);
    Task<List<(int Id, string Code)>> GetRolesByCodes(string[] codes, int tenantId);
    Task<bool> LoginExists(string login, int? excludeUserId, int tenantId);
    Task Deactivate(int id);
}
