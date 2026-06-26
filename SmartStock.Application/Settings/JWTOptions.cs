namespace SmartStock.Application.Settings;

public sealed class JWTOptions
{
    public const string SectionName = "JWT";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Legacy setting. Used when <see cref="AccessTokenDurationInMinutes"/> is not configured.
    /// </summary>
    public int DurationInDays { get; set; }

    public int AccessTokenDurationInMinutes { get; set; } = 2;

    public int RefreshTokenDurationInDays { get; set; } = 7;
}
