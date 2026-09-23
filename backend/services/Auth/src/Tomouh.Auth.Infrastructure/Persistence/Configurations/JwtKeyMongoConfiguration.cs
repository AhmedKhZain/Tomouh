using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Reflection;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Shared.Infrastructure.Features.Persistence;
using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Auth.Infrastructure.Persistence.Configurations;

public class JwtKeyMongoConfiguration : IMongoMappingConfiguration
{
    public static void Configure()
    {
        RegisterBaseMap();

        if (!BsonClassMap.IsClassMapRegistered(typeof(JwtKey)))
        {
            BsonClassMap.RegisterClassMap<JwtKey>(cm =>
            {
                cm.AutoMap();

                cm.GetMemberMap(k => k.KeyId)?.SetElementName("keyId");
                cm.GetMemberMap(k => k.PrivateKeyPem)?.SetElementName("privateKeyPem");
                cm.GetMemberMap(k => k.PublicKeyPem)?.SetElementName("publicKeyPem");
                cm.GetMemberMap(k => k.ExpiresAt)?.SetElementName("expiresAt");
                cm.GetMemberMap(k => k.IsActive)?.SetElementName("isActive");

                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(JwtKey).GetProperty(nameof(JwtKey.Id))!,
                    typeof(JwtKey).GetProperty(nameof(JwtKey.KeyId))!,
                    typeof(JwtKey).GetProperty(nameof(JwtKey.PrivateKeyPem))!,
                    typeof(JwtKey).GetProperty(nameof(JwtKey.PublicKeyPem))!,
                    typeof(BaseEntity<Guid>).GetProperty(nameof(BaseEntity<Guid>.CreatedAt))!,
                    typeof(JwtKey).GetProperty(nameof(JwtKey.ExpiresAt))!,
                    typeof(JwtKey).GetProperty(nameof(JwtKey.IsActive))!,
                    typeof(BaseEntity<Guid>).GetProperty(nameof(BaseEntity<Guid>.CreatedBy))!
                });
            });
        }
    }

    public static async Task RegisterIndexesAsync(IMongoDatabase database, CancellationToken cancellationToken = default)
    {
        var collection = database.GetCollection<JwtKey>("Auth.JwtKeys");

        var activeIndex = new CreateIndexModel<JwtKey>(
            Builders<JwtKey>.IndexKeys.Ascending(k => k.IsActive),
            new CreateIndexOptions { Name = "IX_JwtKeys_IsActive" });

        var keyIdIndex = new CreateIndexModel<JwtKey>(
            Builders<JwtKey>.IndexKeys.Ascending(k => k.KeyId),
            new CreateIndexOptions { Name = "IX_JwtKeys_KeyId", Unique = true });

        using var cursor = await collection.Indexes.ListAsync(cancellationToken);
        var existingIndexes = await cursor.ToListAsync(cancellationToken);
        var existingIndexNames = existingIndexes.Select(idx => idx["name"].AsString).ToHashSet(StringComparer.Ordinal);

        var indexesToCreate = new List<CreateIndexModel<JwtKey>>();

        if (!existingIndexNames.Contains("IX_JwtKeys_IsActive"))
        {
            indexesToCreate.Add(activeIndex);
        }

        if (!existingIndexNames.Contains("IX_JwtKeys_KeyId"))
        {
            indexesToCreate.Add(keyIdIndex);
        }

        if (indexesToCreate.Count > 0)
        {
            await collection.Indexes.CreateManyAsync(indexesToCreate, cancellationToken);
        }
    }

    private static void RegisterBaseMap()
    {
        if (BsonClassMap.IsClassMapRegistered(typeof(BaseEntity<Guid>)))
        {
            return;
        }

        BsonClassMap.RegisterClassMap<BaseEntity<Guid>>(cm =>
        {
            cm.AutoMap();
            var id = cm.GetMemberMap(x => x.Id);
            id?.SetElementName("_id");
            if (id is not null)
                cm.SetIdMember(id);
            cm.GetMemberMap(x => x.CreatedBy)?.SetElementName("createdBy");
            cm.GetMemberMap(x => x.CreatedAt)?.SetElementName("createdAt");
            cm.GetMemberMap(x => x.IsDeleted)?.SetElementName("isDeleted");
        });
    }

    private static void ConfigureCreator<TClass>(BsonClassMap<TClass> cm, MemberInfo[] arguments)
    {
        var creator = cm.CreatorMaps.FirstOrDefault();
        if (creator is null)
        {
            var ctor = typeof(TClass).GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                .FirstOrDefault()
                ?? typeof(TClass).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic)
                    .FirstOrDefault();
            if (ctor is not null)
                creator = cm.MapConstructor(ctor);
        }

        creator?.SetArguments(arguments);
    }
}