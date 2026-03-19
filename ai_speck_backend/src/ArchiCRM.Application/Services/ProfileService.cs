using ArchiCRM.Application.DTOs.Profile;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class ProfileService : IProfileService
{
    private const int TenantId = 1;

    private readonly IProfileRepository _profileRepo;
    private readonly IAuthRepository _authRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IFileStorageService _fileStorage;

    public ProfileService(IProfileRepository profileRepo, IAuthRepository authRepo,
        IPasswordHasher passwordHasher, IFileStorageService fileStorage)
    {
        _profileRepo = profileRepo;
        _authRepo = authRepo;
        _passwordHasher = passwordHasher;
        _fileStorage = fileStorage;
    }

    public async Task<EmployeeProfileDto> GetProfile(int userId)
    {
        var profile = await _profileRepo.GetProfile(userId, TenantId)
            ?? throw new EntityNotFoundException("Профиль", userId);
        return profile;
    }

    public async Task<EmployeeProfileDto> UpdateProfile(int userId, ProfileUpdateDto dto)
    {
        _ = await _profileRepo.GetProfile(userId, TenantId)
            ?? throw new EntityNotFoundException("Профиль", userId);

        if (dto.Phone != null)
            await _profileRepo.UpdatePhone(userId, dto.Phone, TenantId);

        if (dto.Email != null)
            await _profileRepo.UpdateEmail(userId, dto.Email);

        return await GetProfile(userId);
    }

    public async Task<string> UploadAvatar(int userId, Stream fileStream, string fileName)
    {
        var employee = await _authRepo.GetEmployeeByUserId(userId, TenantId)
            ?? throw new DomainException("У пользователя нет привязанного сотрудника");

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowedExtensions.Contains(ext))
            throw new DomainException("Допустимые форматы: JPEG, PNG, WebP");

        var url = await _fileStorage.SaveFile(fileStream, $"{userId}-{Guid.NewGuid()}{ext}", "avatars");
        await _profileRepo.UpdateAvatarUrl(userId, url, TenantId);
        return url;
    }

    public async Task ChangePassword(int userId, ChangePasswordDto dto)
    {
        var user = await _authRepo.GetById(userId)
            ?? throw new EntityNotFoundException("Пользователь", userId);

        if (!_passwordHasher.Verify(dto.CurrentPassword, user.PasswordHash))
            throw new DomainException("Текущий пароль указан неверно");

        var newHash = _passwordHasher.Hash(dto.NewPassword);
        await _authRepo.UpdatePasswordHash(userId, newHash);
    }
}
