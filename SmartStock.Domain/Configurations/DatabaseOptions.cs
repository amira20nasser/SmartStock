namespace SmartStock.Domain.Configurations
{
    public sealed class DatabaseOptions
    {
        public const string SectionName = "Database";

        public string ConnectionString { get; init; } = string.Empty;

        public bool EnableSensitiveDataLogging { get; init; }

        public bool EnableDetailedErrors { get; init; }

        public int CommandTimeoutSeconds { get; init; } = 30;
    }
}
