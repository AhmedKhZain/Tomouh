using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using System.Reflection;

namespace Tomouh.Shared.Infrastructure.Features.Persistence;

public static class MongoInitializationExtensions
{
    /// <summary>
    /// Applies all Mongo class-map configurations and index registrations found in the provided
    /// scanning assembly. The caller must pass its own infrastructure assembly so that its
    /// IMongoMappingConfiguration implementations are discovered.
    /// </summary>
    public static async Task UseSharedMongoInitializationAsync(this IHost app, Assembly scanningAssembly)
    {
        scanningAssembly.ApplyMongoConfigurations();

        using var scope = app.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();

        await scanningAssembly.ApplyMongoIndexesAsync(database);
    }
}