using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SmartStock.Application.Exceptions;
using SmartStock.Configurations;
using SmartStock.Domain.Configurations;
using System.Text;
namespace SmartStock.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddAuthenticationConfigurations(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwt = configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>() ?? throw new NotFoundException("Jwt options is not found");

            services.Configure<JwtOptions>(
                configuration.GetSection(JwtOptions.SectionName));

            services
                .AddAuthentication(options => { 
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; 
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = jwt.ValidateIssuer,
                        ValidateAudience = jwt.ValidateAudience,
                        ValidateLifetime = jwt.ValidateLifetime,
                        ValidateIssuerSigningKey = jwt.ValidateIssuerSigningKey,

                        ValidIssuer = jwt.Issuer,
                        ValidAudience = jwt.Audience,

                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwt.SecretKey))
                    };
                });

            return services;
        }
    }
}
