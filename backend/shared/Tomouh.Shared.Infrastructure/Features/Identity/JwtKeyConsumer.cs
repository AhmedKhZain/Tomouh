using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Consumer side lookup of JWT validation keys. The lookup order is:
/// <list type="number">
///   <item>Redis, the shared cache written by Auth;</item>
///   <item>a first-use lock, so only one instance per key calls Auth;</item>
///   <item>the Auth HTTP API, whose answer is written back to Redis.</item>
/// </list>
/// The process memory cache is handled by <see cref="JwtSignatureKeyResolver"/> before this
/// resolver is ever called. Consumers never read the Auth database: Auth is the single point of
/// trust for public keys.
/// </summary>
public sealed class JwtKeyConsumer : IJwtKeyResolver
{
    private readonly JwtPublicKeyCache _publicKeyCache;
    private readonly ICacheService _lockCache;
    private readonly IJwtKeyRemoteSource _remoteSource;
    private readonly JwtKeyConsumptionOptions _options;
    private readonly ILogger<JwtKeyConsumer> _logger;

    public JwtKeyConsumer(
        JwtPublicKeyCache publicKeyCache,
        ICacheService lockCache,
        IJwtKeyRemoteSource remoteSource,
        IOptions<JwtKeyConsumptionOptions> options,
        ILogger<JwtKeyConsumer> logger)
    {
        _publicKeyCache = publicKeyCache;
        _lockCache = lockCache;
        _remoteSource = remoteSource;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string?> ResolvePublicKeyPemAsync(string keyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return null;
        }

        var cachedPublicKey = await _publicKeyCache.GetPublicKeyPemAsync(keyId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cachedPublicKey))
        {
            return cachedPublicKey;
        }

        var (lockAvailable, lockHandle) = await TryAcquireFetchLockAsync(keyId, cancellationToken);

        if (!lockAvailable)
        {
            // Redis is unreachable: skip coordination and go straight to Auth.
            return await FetchAndCacheAsync(keyId, cancellationToken);
        }

        if (lockHandle is null)
        {
            return await WaitForOtherInstanceThenFetchAsync(keyId, cancellationToken);
        }

        try
        {
            // Another instance may have fetched the key between the cache read and the lock.
            var doubleChecked = await _publicKeyCache.GetPublicKeyPemAsync(keyId, cancellationToken);
            if (!string.IsNullOrWhiteSpace(doubleChecked))
            {
                return doubleChecked;
            }

            return await FetchAndCacheAsync(keyId, cancellationToken);
        }
        finally
        {
            await lockHandle.DisposeAsync();
        }
    }

    private async Task<(bool LockAvailable, IAsyncDisposable? LockHandle)> TryAcquireFetchLockAsync(
        string keyId,
        CancellationToken cancellationToken)
    {
        try
        {
            var lockHandle = await _lockCache.AcquireLockAsync(
                JwtKeyCacheKeys.FetchLock(keyId),
                _options.FetchLockTimeout,
                cancellationToken);

            return (true, lockHandle);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not acquire the JWT key fetch lock for '{KeyId}'. Fetching from Auth directly.", keyId);
            return (false, null);
        }
    }

    private async Task<string?> WaitForOtherInstanceThenFetchAsync(string keyId, CancellationToken cancellationToken)
    {
        var waitUntil = DateTime.UtcNow + _options.FetchLockWait;

        while (DateTime.UtcNow < waitUntil)
        {
            await Task.Delay(_options.FetchLockPollInterval, cancellationToken);

            var cachedPublicKey = await _publicKeyCache.GetPublicKeyPemAsync(keyId, cancellationToken);
            if (!string.IsNullOrWhiteSpace(cachedPublicKey))
            {
                _logger.LogDebug("Another instance fetched the JWT public key '{KeyId}'.", keyId);
                return cachedPublicKey;
            }
        }

        _logger.LogDebug(
            "No instance published the JWT public key '{KeyId}' in time. Fetching it from Auth directly.",
            keyId);

        return await FetchAndCacheAsync(keyId, cancellationToken);
    }

    private async Task<string?> FetchAndCacheAsync(string keyId, CancellationToken cancellationToken)
    {
        var publicKeyPem = await _remoteSource.FetchPublicKeyPemAsync(keyId, cancellationToken);

        if (string.IsNullOrWhiteSpace(publicKeyPem))
        {
            return null;
        }

        await _publicKeyCache.SetPublicKeyAsync(keyId, publicKeyPem, cancellationToken);

        return publicKeyPem;
    }
}
