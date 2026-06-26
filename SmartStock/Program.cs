using SmartStock.Extentions;

namespace SmartStock;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddSwaggerDocumentation();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        await app.SeedDatabaseAsync();

        if (app.Environment.IsDevelopment())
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
            builder.Services.AddJwtAuthentication(builder.Configuration);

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

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        await app.RunAsync();
    }
}
