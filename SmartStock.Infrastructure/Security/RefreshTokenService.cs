using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartStock.Application.Abstractions;
using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;
using SmartStock.Application.Settings;
using SmartStock.Domain.Entities;
using SmartStock.Infrastructure.Persistence.Data.Context;

namespace SmartStock.Infrastructure.Security;

internal sealed class RefreshTokenService : IRefreshTokenService
{
    private readonly SmartStockDbContext _dbContext;
    private readonly JWTOptions _jwtOptions;

    public RefreshTokenService(
        SmartStockDbContext dbContext,
        IOptions<JWTOptions> jwtOptions)
    {
        _dbContext = dbContext;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<RefreshTokenResult> CreateAsync(
        string userId,
        string? ipAddress = null)
    {
        var plainToken = SecureTokenGenerator.GenerateToken();
        var tokenHash = TokenHasher.Hash(plainToken, _jwtOptions.Key);
        var expiresAt = DateTime.UtcNow.Add(JwtTokenLifetime.GetRefreshTokenLifetime(_jwtOptions));

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            CreatedByIp = ipAddress
        };

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();

        return new RefreshTokenResult
        {
            Token = plainToken,
            ExpiresAt = expiresAt.ToLocalTime()
        };
    }

    public async Task<Result<RefreshTokenRotationResult>> RotateAsync(
        string refreshToken,
        string? ipAddress = null)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Result<RefreshTokenRotationResult>.Failure(Error.Unauthorized("Refresh token is required."));

        var tokenHash = TokenHasher.Hash(refreshToken, _jwtOptions.Key);

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (storedToken is null)
            return Result<RefreshTokenRotationResult>.Failure(Error.Unauthorized("Invalid refresh token."));

        if (storedToken.IsRevoked)
        {
            if (storedToken.ReplacedByTokenHash is not null)
                await RevokeAllUserTokensAsync(storedToken.UserId, ipAddress);

            return Result<RefreshTokenRotationResult>.Failure(Error.Unauthorized("Invalid refresh token."));
        }

        if (storedToken.IsExpired)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            storedToken.RevokedByIp = ipAddress;
            await _dbContext.SaveChangesAsync();

            return Result<RefreshTokenRotationResult>.Failure(Error.Unauthorized("Refresh token has expired."));
        }

        var newPlainToken = SecureTokenGenerator.GenerateToken();
        var newTokenHash = TokenHasher.Hash(newPlainToken, _jwtOptions.Key);
        var newExpiresAt = DateTime.UtcNow.Add(JwtTokenLifetime.GetRefreshTokenLifetime(_jwtOptions));

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.RevokedByIp = ipAddress;
        storedToken.ReplacedByTokenHash = newTokenHash;

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = storedToken.UserId,
            TokenHash = newTokenHash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = newExpiresAt,
            CreatedByIp = ipAddress
        };

        _dbContext.RefreshTokens.Add(newRefreshToken);
        await _dbContext.SaveChangesAsync();

        return Result<RefreshTokenRotationResult>.Success(new RefreshTokenRotationResult
        {
            UserId = storedToken.UserId,
            NewRefreshToken = new RefreshTokenResult
            {
                Token = newPlainToken,
                ExpiresAt = newExpiresAt.ToLocalTime()
            }
        });
    }

    public async Task<Result> RevokeAsync(
        string refreshToken,
        string? ipAddress = null)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Result.Failure(Error.Unauthorized("Refresh token is required."));

        var tokenHash = TokenHasher.Hash(refreshToken, _jwtOptions.Key);

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (storedToken is null || !storedToken.IsActive)
            return Result.Success();

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.RevokedByIp = ipAddress;
        await _dbContext.SaveChangesAsync();
        //Console.WriteLine(storedToken.IsActive);
        //Console.WriteLine(storedToken.IsExpired);
        //Console.WriteLine(storedToken.IsRevoked);
        return Result.Success();
    }

    public async Task RevokeAllUserTokensAsync(string userId,string? ipAddress)
    {
        var activeTokens = await _dbContext.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null)
            .ToListAsync();

        foreach (var token in activeTokens)
        {
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedByIp = ipAddress;
        }

        await _dbContext.SaveChangesAsync();
    }
}
