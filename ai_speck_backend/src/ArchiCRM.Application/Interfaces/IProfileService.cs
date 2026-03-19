using ArchiCRM.Application.DTOs.Profile;

namespace ArchiCRM.Application.Interfaces;

public interface IProfileService
{
    Task<EmployeeProfileDto> GetProfile(int userId);
    Task<EmployeeProfileDto> UpdateProfile(int userId, ProfileUpdateDto dto);
    Task<string> UploadAvatar(int userId, Stream fileStream, string fileName);
    Task ChangePassword(int userId, ChangePasswordDto dto);
}
