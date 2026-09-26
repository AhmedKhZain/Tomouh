using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Tomouh.Shared.Infrastructure.Features.Persistence.Contexts;
using Tomouh.Shared.Infrastructure.Features.Persistence.Contexts.Mongo;
using Tomouh.Shared.Kernel.Features;

namespace Tomouh.Shared.Infrastructure.Features.Persistence;

public static class PersistenceServiceExtensions
{
    private const string DefaultDatabaseName = "TomouhAuth";

    /// <summary>
    /// Registers MongoDB services from the given configuration section.
    /// The connection string is read from ConnectionStrings:{sectionName} and the database name
    /// from {sectionName}:DatabaseName.
    /// </summary>
    public static IServiceCollection AddLocalNoSqlUnitOfWorkImplementation<T>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = "MongoDb")
        where T : MongoBaseContext, IUnitOfWork
    {
        var connectionString = configuration.GetConnectionString(sectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"MongoDB connection string '{sectionName}' is missing or empty in configuration. Set ConnectionStrings:{sectionName}.");
        }

        var databaseName = configuration[$"{sectionName}:DatabaseName"];
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            databaseName = DefaultDatabaseName;
        }

        var mongoClient = new MongoClient(connectionString);
        services.AddSingleton<IMongoClient>(mongoClient);
        services.AddScoped<IMongoDatabase>(_ => mongoClient.GetDatabase(databaseName));

        services.AddScoped<IUnitOfWork, T>();
        services.AddScoped<T>();

        return services;
    }

    public static IServiceCollection AddLocalSqlUnitOfWorkImplementation<T>(this IServiceCollection services, Action<DbContextOptionsBuilder> optionsAction)
        where T : DbBaseContext, IUnitOfWork
    {
        services.AddScoped<IUnitOfWork, T>();
        services.AddDbContextFactory<T>(optionsAction);

        return services;
    }
}
