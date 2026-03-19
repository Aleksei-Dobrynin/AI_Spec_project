using ArchiCRM.Application.DTOs.Auth;

namespace ArchiCRM.Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponse> Login(LoginDto dto);
    Task<RefreshResponse> Refresh(string refreshToken);
    Task Logout(int userId);
    Task<UserDetailDto> GetCurrentUser(int userId);
}
