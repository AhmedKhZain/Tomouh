using Microsoft.Extensions.Options;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Infrastructure.Options;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Features.Identity;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// The distributed cache level of the Auth key hierarchy. Reads and writes the Auth owned Redis
/// entries through the <see cref="ICacheService"/> abstraction, which keeps this class free of any
/// Redis client dependency.
/// </summary>
/// <remarks>
/// Public key entries are intentionally not evicted when a key is deactivated: tokens signed with
/// that key must stay verifiable until they expire.
/// </remarks>
public sealed class AuthJwtActiveKeyCache
{
    private readonly ICacheService _cacheService;
    private readonly TimeSpan _activeKeyTimeToLive;
    private readonly TimeSpan _publicKeyTimeToLive;

    public AuthJwtActiveKeyCache(ICacheService cacheService, IOptions<JwtKeyRotationOptions> options)
    {
        _cacheService = cacheService;

        var rotationOptions = options.Value;
        var keyLifetimeInDays = Math.Max(1, rotationOptions.KeyLifetimeInDays);

        _activeKeyTimeToLive = TimeSpan.FromDays(keyLifetimeInDays);
        _publicKeyTimeToLive = TimeSpan.FromDays(keyLifetimeInDays + Math.Max(0, rotationOptions.RotationGracePeriodInDays));
    }

    /// <summary>
    /// Reads the full active key (identifier, public and private PEM) from the distributed cache.
    /// </summary>
    public async Task<JwtKeyMaterial?> GetActiveKeyAsync(CancellationToken cancellationToken = default)
    {
        var record = await _cacheService.GetAsync<JwtActiveKeyRecord>(JwtKeyCacheKeys.ActiveKey, cancellationToken);

        return record?.ToMaterial();
    }

    /// <summary>
    /// Reads the cached public key of a specific key identifier.
    /// </summary>
    public async Task<string?> GetPublicKeyAsync(string keyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return null;
        }

        var descriptor = await _cacheService.GetAsync<PublicKeyDescriptor>(
            JwtKeyCacheKeys.PublicKey(keyId),
            cancellationToken);

        return descriptor?.PublicKeyPem;
    }

    /// <summary>
    /// Caches the public key of a specific key identifier.
    /// </summary>
    public Task<bool> SetPublicKeyAsync(string keyId, string publicKeyPem, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(publicKeyPem))
        {
            return Task.FromResult(false);
        }

        return _cacheService.SetAsync(
            JwtKeyCacheKeys.PublicKey(keyId),
            new PublicKeyDescriptor(keyId, publicKeyPem),
            _publicKeyTimeToLive,
            cancellationToken);
    }

    /// <summary>
    /// Publishes a key as the active signing key and refreshes its cached public key.
    /// </summary>
    public async Task<bool> SetActiveKeyAsync(JwtKeyMaterial key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (string.IsNullOrWhiteSpace(key.PublicKeyPem) || !key.CanSign)
        {
            return false;
        }

        // Public key first, then the single active record: a consumer that only needs validation
        // never observes an active key without its public half.
        await SetPublicKeyAsync(key.KeyId, key.PublicKeyPem, cancellationToken);

        var record = new JwtActiveKeyRecord(
            key.KeyId,
            key.PublicKeyPem,
            key.PrivateKeyPem!,
            key.ExpiresAt ?? DateTime.UtcNow.Add(_activeKeyTimeToLive));

        return await _cacheService.SetAsync(
            JwtKeyCacheKeys.ActiveKey,
            record,
            _activeKeyTimeToLive,
            cancellationToken);
    }

    /// <summary>
    /// Caches every public key that may still validate a signature.
    /// </summary>
    public async Task CachePublicKeysAsync(IReadOnlyList<JwtKeyMaterial> keys, CancellationToken cancellationToken = default)
    {
        foreach (var key in keys)
        {
            await SetPublicKeyAsync(key.KeyId, key.PublicKeyPem, cancellationToken);
        }
    }
}
