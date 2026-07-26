using SmartStock.Application;
using SmartStock.Configurations;
using SmartStock.Extensions;
using SmartStock.Infrastructure;
using System.Text.Json.Serialization;

namespace SmartStock
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            // API Documentations
            builder.Services.AddEndpointsApiExplorer(); // Required only for mimal APIs
            builder.Services.AddSwaggerDocumentation(builder.Configuration);
            
            // DI
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddScoped<SmartStock.Middlewares.RequireSetupMiddleware>();

            // Auth
            builder.Services.AddAuthenticationConfigurations(builder.Configuration);

            //Exceptions 
            builder.Services.AddExceptionHandling();
            builder.Services.AddProblemDetails();

            var app = builder.Build();

            app.SeedDatabaseAsync().GetAwaiter().GetResult();

            // Use Exceptions 
            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // API Documentation + API UI
                // Swagger + SwaggerUI
                app.UseSwaggerDocumentation();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<SmartStock.Middlewares.RequireSetupMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
