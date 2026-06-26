using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using SmartStock.Application.Settings;

namespace SmartStock.Infrastructure.Security;

internal static class TokenHasher
{
    public static string Hash(string token, string pepper)
    {
        var pepperBytes = Encoding.UTF8.GetBytes(pepper);
        var tokenBytes = Encoding.UTF8.GetBytes(token);

        using var hmac = new HMACSHA256(pepperBytes);
        var hashBytes = hmac.ComputeHash(tokenBytes);
        return Convert.ToBase64String(hashBytes);
    }
}

internal static class SecureTokenGenerator
{
    public static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}

internal static class JwtTokenLifetime
{
    public static TimeSpan GetAccessTokenLifetime(JWTOptions options)
    {
        if (options.AccessTokenDurationInMinutes > 0)
            return TimeSpan.FromMinutes(options.AccessTokenDurationInMinutes);

        if (options.DurationInDays > 0)
            return TimeSpan.FromDays(options.DurationInDays);

        return TimeSpan.FromMinutes(15);
    }

    public static TimeSpan GetRefreshTokenLifetime(JWTOptions options) =>
        TimeSpan.FromDays(options.RefreshTokenDurationInDays > 0
            ? options.RefreshTokenDurationInDays
            : 7);
}
