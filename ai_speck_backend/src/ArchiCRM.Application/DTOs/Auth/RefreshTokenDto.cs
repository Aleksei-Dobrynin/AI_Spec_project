namespace ArchiCRM.Application.DTOs.Auth;

public class RefreshTokenDto
{
    /// <summary>
    /// Фронтенд отправляет { "refreshToken": "..." }
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;
}
