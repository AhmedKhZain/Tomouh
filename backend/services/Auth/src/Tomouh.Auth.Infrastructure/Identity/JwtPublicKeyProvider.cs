using Microsoft.Extensions.DependencyInjection;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Entities;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Resolves public validation keys through the same three level hierarchy as the signing provider,
/// but never exposes private key material. It is used by Auth's own JWT validation and by the
/// public key endpoints, so both serve exactly the same view of the key set.
/// </summary>
public sealed class JwtPublicKeyProvider : IJwtPublicKeyProvider
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly JwtSigningKeyCache _memoryCache;
    private readonly AuthJwtActiveKeyCache _distributedCache;

    public JwtPublicKeyProvider(
        IServiceScopeFactory scopeFactory,
        JwtSigningKeyCache memoryCache,
        AuthJwtActiveKeyCache distributedCache)
    {
        _scopeFactory = scopeFactory;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
    }

    public async Task<JwtKeyMaterial?> GetActivePublicKeyAsync(CancellationToken cancellationToken = default)
    {
        var cachedKey = _memoryCache.Current;
        if (cachedKey is not null)
        {
            return ToPublicMaterial(cachedKey);
        }

        var distributedKey = await _distributedCache.GetActiveKeyAsync(cancellationToken);
        if (distributedKey is not null)
        {
            _memoryCache.Set(distributedKey);
            return ToPublicMaterial(distributedKey);
        }

        var persistedKey = await WithRepositoryAsync(repository => repository.GetActiveKeyAsync(cancellationToken));
        if (persistedKey is null)
        {
            return null;
        }

        var material = ToMaterial(persistedKey);

        _memoryCache.Set(material);
        await _distributedCache.SetActiveKeyAsync(material, cancellationToken);

        return ToPublicMaterial(material);
    }

    public async Task<JwtKeyMaterial?> GetPublicKeyAsync(string keyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return null;
        }

        var activeKey = _memoryCache.Current;
        if (activeKey is not null && string.Equals(activeKey.KeyId, keyId, StringComparison.Ordinal))
        {
            return ToPublicMaterial(activeKey);
        }

        var cachedPublicKey = await _distributedCache.GetPublicKeyAsync(keyId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cachedPublicKey))
        {
            return new JwtKeyMaterial(keyId, cachedPublicKey);
        }

        var persistedKey = await WithRepositoryAsync(repository => repository.GetByKeyIdAsync(keyId, cancellationToken));
        if (persistedKey is null)
        {
            return null;
        }

        await _distributedCache.SetPublicKeyAsync(persistedKey.KeyId, persistedKey.PublicKeyPem, cancellationToken);

        return new JwtKeyMaterial(persistedKey.KeyId, persistedKey.PublicKeyPem, null, persistedKey.ExpiresAt);
    }

    public async Task<IReadOnlyList<JwtKeyMaterial>> GetUsablePublicKeysAsync(CancellationToken cancellationToken = default)
    {
        var persistedKeys = await WithRepositoryAsync(repository => repository.GetUsableKeysAsync(cancellationToken));

        var materials = persistedKeys
            .Select(key => new JwtKeyMaterial(key.KeyId, key.PublicKeyPem, null, key.ExpiresAt))
            .ToList();

        await _distributedCache.CachePublicKeysAsync(materials, cancellationToken);

        return materials;
    }

    private async Task<TResult> WithRepositoryAsync<TResult>(Func<IJwtKeyRepository, Task<TResult>> operation)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();

        return await operation(repository);
    }

    private static JwtKeyMaterial ToMaterial(JwtKey key)
        => new(key.KeyId, key.PublicKeyPem, key.PrivateKeyPem, key.ExpiresAt);

    private static JwtKeyMaterial ToPublicMaterial(JwtKeyMaterial material)
        => new(material.KeyId, material.PublicKeyPem, null, material.ExpiresAt);
}
