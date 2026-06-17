using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SmartStock.Application.Settings;
using System.Text;

namespace SmartStock.Extentions
{
    public static class AuthenticationServiceCollectionExtensions
        {
            public static IServiceCollection AddJwtAuthentication(
                this IServiceCollection services,
                IConfiguration configuration)
            {
                var jwtSection = configuration.GetSection("JWT");
                var jwt = jwtSection.Get<JWTOptions>();

                services.Configure<JWTOptions>(jwtSection);

                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwt!.Key)),

                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,

                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true
                    };
                });

                return services;
            }
        }
    }
