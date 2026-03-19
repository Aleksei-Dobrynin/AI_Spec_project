using ArchiCRM.Application.DTOs.Profile;

namespace ArchiCRM.Application.Interfaces;

public interface IProfileRepository
{
    Task<EmployeeProfileDto?> GetProfile(int userId, int tenantId);
    Task UpdatePhone(int userId, string? phone, int tenantId);
    Task UpdateEmail(int userId, string? email);
    Task UpdateAvatarUrl(int userId, string avatarUrl, int tenantId);
}
