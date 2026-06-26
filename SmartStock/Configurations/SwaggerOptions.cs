namespace SmartStock.Configurations
{
    public sealed class SwaggerOptions
    {
        public const string SectionName = "Swagger";

        public string Title { get; init; } = "Your API";

        public string Version { get; init; } = "v1";

        public string Description { get; init; } = string.Empty;

        public string ContactName { get; init; } = string.Empty;

        public string ContactEmail { get; init; } = string.Empty;

        public string LicenseName { get; init; } = string.Empty;

        public string LicenseUrl { get; init; } = string.Empty;

        public bool EnableSwagger { get; init; } = true;

        public bool EnableSwaggerUI { get; init; } = true;
    }
}
