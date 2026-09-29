using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using System.Reflection;

namespace Tomouh.Shared.Infrastructure.Features.Persistence;

public static class MongoMappingExtensions
{
    /// <summary>
    /// Scans the given assembly and invokes Configure() on all classes implementing IMongoMappingConfiguration.
    /// </summary>
    public static void ApplyMongoConfigurations(this Assembly assembly)
    {
        // MongoDB.Bson 3.x refuses to serialize a Guid whose representation is Unspecified.
        // Register the standard representation before any class map is built so every entity
        // (including inherited BaseEntity identifiers) uses the same encoding.
        BsonSerializer.TryRegisterSerializer(typeof(Guid), new GuidSerializer(GuidRepresentation.Standard));

        var configurationTypes = GetMappingConfigurationTypes(assembly);

        foreach (var type in configurationTypes)
        {
            var method = type.GetMethod(nameof(IMongoMappingConfiguration.Configure), BindingFlags.Public | BindingFlags.Static);
            method?.Invoke(null, null);
        }
    }

    /// <summary>
    /// Scans the given assembly and creates indexes for all configurations implementing RegisterIndexesAsync.
    /// </summary>
    public static async Task ApplyMongoIndexesAsync(this Assembly assembly, IMongoDatabase database, CancellationToken cancellationToken = default)
    {
        var configurationTypes = GetMappingConfigurationTypes(assembly);

        foreach (var type in configurationTypes)
        {
            var method = type.GetMethod(nameof(IMongoMappingConfiguration.RegisterIndexesAsync), BindingFlags.Public | BindingFlags.Static);
            if (method is not null)
            {
                var task = (Task)method.Invoke(null, new object[] { database, cancellationToken })!;
                await task;
            }
        }
    }

    private static IEnumerable<Type> GetMappingConfigurationTypes(Assembly assembly)
    {
        return assembly.GetTypes()
            .Where(t => typeof(IMongoMappingConfiguration).IsAssignableFrom(t)
                     && t is { IsClass: true, IsAbstract: false });
    }
}