namespace ArchiCRM.Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, int ExpiresIn) GenerateAccessToken(int userId, string login, string[] roles, string[] permissions);
}
