using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.Services.Auth;

namespace SmartStock.Middlewares
{
    public class RequireSetupMiddleware(ISetupService setupService) : IMiddleware
    {
       
        private static readonly string[] AllowedPaths = new[]
        {
            "/api/setup/status",
            "/api/setup/admin"
        };

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            var requireSetup = await setupService.RequireSetupAsync();

            if (requireSetup)
            {
                if (IsAllowedPath(path))
                {
                    await next(context);
                    return;
                }

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Setup required",
                    message = "No admin account exists yet. Complete setup first."
                });
                return;
            }

            await next(context);
        }

        private static bool IsAllowedPath(string path)
        {
            foreach (var allowed in AllowedPaths)
            {
                if (path.Equals(allowed, StringComparison.OrdinalIgnoreCase))
                    return true;

                if (path.StartsWith(allowed + "/", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
