using Auth.API.Entities;
using Auth.API.Services.AuthService.Dtos;

namespace Auth.API.Services.AuthService
{
    public interface ITokenService
    {
        Task<string> GenerateAndSaveRefreshTokenAsync(User user);
        Task<User?> ValidateRefreshTokenAsync(Guid userId, string refreshToken);

        Task<TokenResponseDto> GenerateTokens(User user);

        string GenerateRefreshToken();
    }
}