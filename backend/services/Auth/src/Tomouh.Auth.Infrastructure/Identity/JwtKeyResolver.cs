using MongoDB.Driver;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Resolves JWT public keys directly from the Mongo store for token signature validation.
/// The synchronous surface is intentional: the JwtBearer issuer signing key resolver is synchronous.
/// </summary>
public class JwtKeyResolver : IJwtKeyResolver
{
    private const string CollectionName = "Auth.JwtKeys";

    private readonly IMongoCollection<JwtKey> _keys;

    public JwtKeyResolver(IMongoClient client, string databaseName)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (string.IsNullOrWhiteSpace(databaseName)) throw new ArgumentException("A Mongo database name is required.", nameof(databaseName));

        var database = client.GetDatabase(databaseName);
        _keys = database.GetCollection<JwtKey>(CollectionName);
    }

    public IReadOnlyList<PublicKeyDescriptor> ResolveKeys(string? kid)
    {
        var builder = Builders<JwtKey>.Filter;
        var filters = new List<FilterDefinition<JwtKey>>
        {
            builder.Gt(k => k.ExpiresAt, DateTime.UtcNow)
        };

        if (!string.IsNullOrWhiteSpace(kid))
        {
            filters.Add(builder.Eq(k => k.KeyId, kid));
        }

        var keys = _keys.Find(builder.And(filters)).ToList();

        return keys
            .Select(k => new PublicKeyDescriptor(k.KeyId, k.PublicKeyPem))
            .ToList();
    }
}