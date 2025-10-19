using BreweryApi.Bootstrapper;
using BreweryApi.Models;
using Microsoft.AspNetCore.Builder;

namespace BreweryApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register all services (DI, HttpClients, Repositories)
            ServiceBootstrapper.RegisterDependencies(builder.Services, builder.Configuration);

            // Add Controllers, Swagger, etc.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure middleware pipeline
            MiddlewareBootstrapper.ConfigureMiddleware(app);

            // Map endpoints
            app.MapControllers();

            app.Run();
        }
    }
}
