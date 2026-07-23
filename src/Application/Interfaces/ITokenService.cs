using ProductApi.Application.DTOs;

namespace ProductApi.Application.Interfaces;

public interface ITokenService
{
    LoginResponseDto GenerateTokens(string username);
    LoginResponseDto RefreshTokens(string expiredAccessToken, string refreshToken);
}
