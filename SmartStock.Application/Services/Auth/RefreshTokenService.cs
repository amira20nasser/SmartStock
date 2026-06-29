using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;


namespace SmartStock.Application.Services.Auth
{
    public class RefreshTokenService : IRefreshTokenService
    {
        public Task<RefreshTokenResult> CreateAsync(string userId, int maxActiveSessions = 5)
        {
            throw new NotImplementedException();
        }

        public Task RevokeAllUserTokensAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task RevokeTokenAsync(string refreshToken)
        {
            throw new NotImplementedException();
        }

        public Task<RefreshTokenValidationResult> ValidateAsync(string refreshToken)
        {
            throw new NotImplementedException();
        }
    }
}
