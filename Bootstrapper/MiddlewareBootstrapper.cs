using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace BreweryApi.Bootstrapper
{
    /// <summary>
    /// Configures global middleware like exception handling, HTTPS redirection, and Swagger.
    /// </summary>
    public static class MiddlewareBootstrapper
    {
        public static void ConfigureMiddleware(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        context.Response.StatusCode = 500;
                        context.Response.ContentType = "application/json";

                        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                        var error = exceptionHandlerPathFeature?.Error;

                        var response = new
                        {
                            message = "An unexpected error occurred.",
                        };

                        await context.Response.WriteAsJsonAsync(response);
                    });
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthentication(); 
            app.UseAuthorization();
        }
    }
}
