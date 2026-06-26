namespace SmartStock.Configurations
{
    public sealed class ApplicationOptions
    {
        public const string SectionName = "Application";

        /// <summary>
        /// Name of the application.
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Environment name (Development, Staging, Production).
        /// </summary>
        public string Environment { get; init; } = string.Empty;

        /// <summary>
        /// Base URL of the API.
        /// </summary>
        public string BaseUrl { get; init; } = string.Empty;

        /// <summary>
        /// Base URL of the frontend application.
        /// </summary>
        public string FrontendUrl { get; init; } = string.Empty;

        /// <summary>
        /// Default culture (e.g. en-US, ar-EG).
        /// </summary>
        public string DefaultCulture { get; init; } = "en-US";

        /// <summary>
        /// Default page size for paginated endpoints.
        /// </summary>
        public int DefaultPageSize { get; init; } = 10;

        /// <summary>
        /// Maximum page size allowed.
        /// </summary>
        public int MaxPageSize { get; init; } = 100;

        /// <summary>
        /// Whether seed data should run on startup.
        /// </summary>
        public bool SeedDatabase { get; init; }

        /// <summary>
        /// Whether detailed errors are enabled.
        /// </summary>
        public bool EnableDetailedErrors { get; init; }
    }
}
