

using ChatApp.Domain.Entities;
using ChatApp.Domain.Helpers.Auth;

namespace ChatApp.Domain.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(string email, string password);
        Task<AuthResponse> RefreshTokenAsync(string accessToken, string refreshToken);
        Task<bool> ValidateRefreshTokenAsync(string refreshToken);
        Task<string> GenerateAccessTokenAsync(string userId, string email, List<string> roles);
        Task<string> GenerateRefreshTokenAsync();
        Task<RefreshToken> SaveRefreshTokenAsync(string userId, string refreshToken, DateTime expiryDate);
    }
}
