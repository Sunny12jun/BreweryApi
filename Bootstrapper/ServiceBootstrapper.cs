using BreweryApi.Models;
using BreweryApi.Repositories;
using BreweryApi.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.ComponentModel;

namespace BreweryApi.Bootstrapper
{
    /// <summary>
    /// Registers all services, HttpClients, repositories, and caching.
    /// </summary>
    public static class ServiceBootstrapper
    {
        public static void RegisterDependencies(IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt"); 
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],     
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]))
                };
            });
            // Bind External API settings
            services.Configure<ExternalApiSettings>(
                configuration.GetSection("ExternalApis"));

            // Named HttpClient for external brewery API
            var openBreweryBaseUrl = configuration["ExternalApis:OpenBreweryApiBaseUrl"]
                                     ?? "https://api.openbrewerydb.org/v1/";

            services.AddHttpClient("OpenBrewery", client =>
            {
                client.BaseAddress = new Uri(openBreweryBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            services.AddMemoryCache();
            services.AddSingleton<IBreweryRepository, BreweryRepository>();
            services.AddScoped<IBreweryService, BreweryService>();
        }
    }
}
