using System.Security.Cryptography;
using System.Text;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services.Auth;

public class RefreshTokenService(IUnitOfWork unitOfWork) : IRefreshTokenService
{
    private readonly IGenericRepository<RefreshToken, Guid> _repository =
        unitOfWork.GetRepository<RefreshToken, Guid>();

    private const int RefreshTokenLifetimeDays = 7;

    public async Task<RefreshTokenResult> CreateAsync(
        string userId,
        int maxActiveSessions = 5)
    {
        await RevokeOldSessionsAsync(userId, maxActiveSessions);

        var plainToken = GenerateToken();

        var refreshToken = new RefreshToken
        {
            UserId = userId,
            TokenHash = ComputeHash(plainToken),
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays)
        };

        await _repository.AddAsync(refreshToken);

        await unitOfWork.SaveChangesAsync();

        return new RefreshTokenResult
        {
            Token = plainToken,
            ExpiresAt = refreshToken.ExpiresAtUtc
        };
    }

    public async Task<RefreshTokenValidationResult> ValidateAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new UnauthorizedException("Refresh token is missing.");

        var hash = ComputeHash(refreshToken);

        var token = await _repository.FirstOrDefaultAsync(
            new RefreshTokenByHashSpecification(hash))
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (token.IsRevoked)
            throw new UnauthorizedException("Refresh token has been revoked.");

        if (token.IsExpired)
            throw new UnauthorizedException("Refresh token has expired.");

        return new RefreshTokenValidationResult
        {

            UserId = token.UserId,
            RefreshToken = refreshToken,
            ExpiresAt = token.ExpiresAtUtc
        };
    }

    public async Task RevokeTokenAsync(string userId, string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var hash = ComputeHash(refreshToken);

        var token = await _repository.FirstOrDefaultAsync(
            new RefreshTokenByHashAndUserIdSpecification(userId, hash));

        if (token is null || token.IsRevoked)
            throw new UnauthorizedException("You Couldn't Logout. You already Logged out");
            //return;

        token.RevokedAtUtc = DateTime.UtcNow;

        _repository.Update(token);

        await unitOfWork.SaveChangesAsync();
    }

    public async Task RevokeAllUserTokensAsync(string userId)
    {
        var tokens = await _repository.ListAsync(
            new ActiveRefreshTokensForUserSpecification(userId));

        if (tokens.Count == 0)
            return;

        foreach (var token in tokens)
        {
            token.RevokedAtUtc = DateTime.UtcNow;
            _repository.Update(token);
        }

        await unitOfWork.SaveChangesAsync();
    }

    private async Task RevokeOldSessionsAsync(
        string userId,
        int maxActiveSessions)
    {
        var tokens = (await _repository.ListAsync(
                new ActiveRefreshTokensForUserSpecification(userId)))
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();

        if (tokens.Count < maxActiveSessions)
            return;

        foreach (var token in tokens.Skip(maxActiveSessions - 1))
        {
            token.RevokedAtUtc = DateTime.UtcNow;
            _repository.Update(token);
        }
    }

    private static string GenerateToken()
    {
        Span<byte> bytes = stackalloc byte[64];

        RandomNumberGenerator.Fill(bytes);

        return Convert.ToBase64String(bytes);
    }

    private static string ComputeHash(string token)
    {
        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }
}