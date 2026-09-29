using Microsoft.Extensions.DependencyInjection;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Entities;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Resolves the active signing key through a three level hierarchy:
/// <list type="number">
///   <item>the process heap (<see cref="JwtSigningKeyCache"/>), served without any I/O;</item>
///   <item>the distributed cache (<see cref="AuthJwtActiveKeyCache"/>), shared by every instance;</item>
///   <item>MongoDB through <see cref="IJwtKeyRepository"/>, the source of truth.</item>
/// </list>
/// This is the only provider that returns private key material.
/// </summary>
public sealed class JwtSigningKeyProvider : IJwtSigningKeyProvider
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly JwtSigningKeyCache _memoryCache;
    private readonly AuthJwtActiveKeyCache _distributedCache;

    public JwtSigningKeyProvider(
        IServiceScopeFactory scopeFactory,
        JwtSigningKeyCache memoryCache,
        AuthJwtActiveKeyCache distributedCache)
    {
        _scopeFactory = scopeFactory;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
    }

    public async Task<JwtKeyMaterial?> GetActiveSigningKeyAsync(CancellationToken cancellationToken = default)
    {
        var cachedKey = _memoryCache.Current;
        if (cachedKey is not null)
        {
            return cachedKey;
        }

        var distributedKey = await _distributedCache.GetActiveKeyAsync(cancellationToken);
        if (distributedKey is not null)
        {
            _memoryCache.Set(distributedKey);
            return distributedKey;
        }

        var persistedKey = await WithRepositoryAsync(repository => repository.GetActiveKeyAsync(cancellationToken));
        if (persistedKey is null)
        {
            return null;
        }

        var material = new JwtKeyMaterial(
            persistedKey.KeyId,
            persistedKey.PublicKeyPem,
            persistedKey.PrivateKeyPem,
            persistedKey.ExpiresAt);

        _memoryCache.Set(material);
        await _distributedCache.SetActiveKeyAsync(material, cancellationToken);

        return material;
    }

    private async Task<TResult> WithRepositoryAsync<TResult>(Func<IJwtKeyRepository, Task<TResult>> operation)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();

        return await operation(repository);
    }
}
