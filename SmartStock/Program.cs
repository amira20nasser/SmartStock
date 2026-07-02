using SmartStock.Extensions;
using SmartStock.Application;
using SmartStock.Infrastructure;
using SmartStock.Configurations;

namespace SmartStock
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // API Documentations
            builder.Services.AddEndpointsApiExplorer(); // Required only for mimal APIs
            builder.Services.AddSwaggerDocumentation(builder.Configuration);
            
            // DI
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);

            // Auth
            builder.Services.AddAuthenticationConfigurations(builder.Configuration);

            //Exceptions 
            builder.Services.AddExceptionHandling();
            builder.Services.AddProblemDetails();

            var app = builder.Build();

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

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}