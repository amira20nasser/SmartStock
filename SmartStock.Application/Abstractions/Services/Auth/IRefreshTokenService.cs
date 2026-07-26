using SmartStock.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.Abstractions.Services.Auth
{
    public interface IRefreshTokenService
    {
        Task<RefreshTokenResult> CreateAsync(string userId, int maxActiveSessions = 5);

        Task<RefreshTokenValidationResult> ValidateAsync(string refreshToken);
        Task RevokeAllUserTokensAsync(string userId);
        Task RevokeTokenAsync(string userId, string refreshToken);

    }
}
