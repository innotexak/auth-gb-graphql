using Auth.API.Data;
using Auth.API.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Auth.API.Services.AuthService.Dtos;
using Auth.API.Helpers;

namespace Auth.API.Services.AuthService
{
    public class TokenService : ITokenService
    {
        private readonly AuthDBContext _dbContext;
        private readonly AuthHelpers _authHelpers;

        public TokenService(AuthDBContext dbContext, AuthHelpers authHelpers)
        {
            _dbContext = dbContext;
            _authHelpers = authHelpers;

        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<TokenResponseDto> GenerateTokens(User user)
        {
            return new TokenResponseDto
            {
                AccessToken = _authHelpers.CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
            };
        }

        public async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var tokens = await _dbContext.Authentication
                .Where(a => a.UserId == user.Id)
                .OrderBy(a => a.RefreshTokenExpiryTime)
                .ToListAsync();

            var newRefreshToken = GenerateRefreshToken();
            var expiry = DateTime.UtcNow.AddDays(7);

            if (tokens.Count < 2)
            {
                var authentication = new Authentication
                {
                    UserId = user.Id,
                    Role = "User",
                    RefreshToken = newRefreshToken,
                    RefreshTokenExpiryTime = expiry
                };

                _dbContext.Authentication.Add(authentication);
            }
            else
            {
                var tokenToUpdate = tokens.First();
                tokenToUpdate.RefreshToken = newRefreshToken;
                tokenToUpdate.RefreshTokenExpiryTime = expiry;
                _dbContext.Authentication.Update(tokenToUpdate);
            }

            await _dbContext.SaveChangesAsync();
            return newRefreshToken;
        }

        public async Task<User?> ValidateRefreshTokenAsync(Guid userId, string refreshToken)
        {
            var auth = await _dbContext.Authentication
                .Include(a => a.User)
                .FirstOrDefaultAsync(a =>
                    a.UserId == userId &&
                    a.RefreshToken == refreshToken &&
                    a.RefreshTokenExpiryTime > DateTime.UtcNow
                );

            return auth?.User;
        }
    }
}
