using Scalar.AspNetCore;
using Tomouh.Auth.Application;
using Tomouh.Auth.Infrastructure;
using Tomouh.Shared.Infrastructure.Features.Persistence;
using Tomouh.Shared.Kernel.CommonBehaviors;

namespace Tomouh.Auth.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);



        builder.Services.AddAuthApplication()
            .AddAuthInfrastructure(builder.Configuration)
            .AddAuthPresentation(builder.Configuration);

        var app = builder.Build();

        await app.UseSharedMongoInitializationAsync(typeof(Tomouh.Auth.Infrastructure.DependencyInjection).Assembly);

        app.UseGlobalExceptionHandling();

        if (app.Environment.IsDevelopment())
        {
        }

        app.UseSwagger();

        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tomouh API v1");
        });

        app.MapScalarApiReference(options =>
        {
            options.WithOpenApiRoutePattern("/swagger/v1/swagger.json");
        });

        app.MapOpenApi();

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
