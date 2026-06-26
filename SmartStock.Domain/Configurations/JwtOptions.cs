namespace SmartStock.Domain.Configurations
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; init; } = string.Empty;

        public string Audience { get; init; } = string.Empty;

        public string SecretKey { get; init; } = string.Empty;

        public int ExpiryInMinutes { get; init; }

        public bool ValidateIssuer { get; init; } = true;

        public bool ValidateAudience { get; init; } = true;

        public bool ValidateLifetime { get; init; } = true;

        public bool ValidateIssuerSigningKey { get; init; } = true;
    }
}
