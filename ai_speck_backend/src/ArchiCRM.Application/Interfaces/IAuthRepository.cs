using ArchiCRM.Domain.Entities.Auth;
using ArchiCRM.Domain.Entities.Organization;

namespace ArchiCRM.Application.Interfaces;

public interface IAuthRepository
{
    Task<UserAccount?> GetByLogin(string login, int tenantId);
    Task<UserAccount?> GetByRefreshToken(string refreshToken);
    Task<UserAccount?> GetById(int userId);
    Task<Employee?> GetEmployeeByUserId(int userId, int tenantId);
    Task<string?> GetPositionName(int positionId, int tenantId);
    Task UpdateRefreshToken(int userId, string? token, DateTime? expires);
    Task UpdateLastLogin(int userId);
    Task UpdatePasswordHash(int userId, string passwordHash);
}
