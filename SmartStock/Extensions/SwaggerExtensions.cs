using Microsoft.OpenApi;
using SmartStock.Configurations;


namespace SmartStock.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var swagger = configuration
                .GetSection(SwaggerOptions.SectionName)
                .Get<SwaggerOptions>()!;

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(swagger.Version, new OpenApiInfo
                {
                    Title = swagger.Title,
                    Version = swagger.Version,
                    Description = swagger.Description
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                });

                options.AddSecurityRequirement((document) => new OpenApiSecurityRequirement
                {
                    {
                       new OpenApiSecuritySchemeReference("Bearer",document),
                       []
                    }
                });
            });

            
            return services;
        }

        public static WebApplication UseSwaggerDocumentation(
            this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseReDoc(options =>
            {
                options.RoutePrefix = "docs";
                options.SpecUrl("/swagger/v1/swagger.json");
                options.DocumentTitle = "SmartStock API Documentation";
            }); 
            return app;
        }
    }
}
