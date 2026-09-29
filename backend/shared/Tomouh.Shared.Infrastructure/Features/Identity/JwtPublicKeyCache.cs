using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Features.Identity;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Typed accessor over the shared Redis cache for public signing keys. Public keys are safe to
/// share between services; the private key never leaves Auth.
/// </summary>
/// <remarks>
/// The cache is best effort: a Redis outage must never prevent a consumer from validating a
/// token, so read and write failures are logged and reported as a miss.
/// </remarks>
public sealed class JwtPublicKeyCache
{
    private readonly ICacheService _cacheService;
    private readonly JwtKeyConsumptionOptions _options;
    private readonly ILogger<JwtPublicKeyCache> _logger;

    public JwtPublicKeyCache(
        ICacheService cacheService,
        IOptions<JwtKeyConsumptionOptions> options,
        ILogger<JwtPublicKeyCache> logger)
    {
        _cacheService = cacheService;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Reads the cached public key of a specific key identifier.
    /// </summary>
    public async Task<string?> GetPublicKeyPemAsync(string keyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return null;
        }

        try
        {
            var descriptor = await _cacheService.GetAsync<PublicKeyDescriptor>(
                JwtKeyCacheKeys.PublicKey(keyId),
                cancellationToken);

            return descriptor?.PublicKeyPem;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read the cached public key '{KeyId}' from Redis.", keyId);
            return null;
        }
    }

    /// <summary>
    /// Caches the public key of a specific key identifier.
    /// </summary>
    public async Task SetPublicKeyAsync(string keyId, string publicKeyPem, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(publicKeyPem))
        {
            return;
        }

        try
        {
            await _cacheService.SetAsync(
                JwtKeyCacheKeys.PublicKey(keyId),
                new PublicKeyDescriptor(keyId, publicKeyPem),
                _options.CacheTimeToLive,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not cache the public key '{KeyId}' in Redis.", keyId);
        }
    }
}
