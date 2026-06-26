namespace SmartStock.Configurations
{
    public sealed class MailOptions
    {
        public const string SectionName = "Mail";

        public string Host { get; init; } = string.Empty;

        public int Port { get; init; }

        public string Email { get; init; } = string.Empty;

        public string Password { get; init; } = string.Empty;

        public string DisplayName { get; init; } = string.Empty;

        public bool EnableSsl { get; init; } = true;
    }
}
