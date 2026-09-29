using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Feeds the JwtBearer middleware with signing keys through a two level strategy:
/// the process local <see cref="IJwtKeyStore"/> is always consulted first (no I/O at all), and the
/// service specific <see cref="IJwtKeyResolver"/> acts as a fallback. Keys pulled from the fallback
/// are promoted into the store, so the remote lookup is paid at most once per key identifier.
/// </summary>
public sealed class JwtSignatureKeyResolver
{
    private readonly IJwtKeyStore _keyStore;
    private readonly IJwtKeyResolver? _keyResolver;
    private readonly ILogger<JwtSignatureKeyResolver> _logger;

    public JwtSignatureKeyResolver(
        IJwtKeyStore keyStore,
        IJwtKeyResolver? keyResolver,
        ILogger<JwtSignatureKeyResolver> logger)
    {
        _keyStore = keyStore;
        _keyResolver = keyResolver;
        _logger = logger;
    }

    /// <summary>
    /// Resolves the keys to try when validating a token signature.
    /// </summary>
    /// <param name="keyId">The key identifier from the JWT header, when present.</param>
    public IEnumerable<SecurityKey> Resolve(string? keyId)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return _keyStore.Values;
        }

        if (_keyStore.TryGet(keyId, out var cachedKey))
        {
            return [cachedKey];
        }

        var resolvedKey = ResolveFromKeyResolver(keyId);
        if (resolvedKey is not null)
        {
            return [resolvedKey];
        }

        _logger.LogWarning(
            "No validation key available for '{KeyId}'. Register an '{Resolver}' that can reach the Auth service.",
            keyId,
            nameof(IJwtKeyResolver));

        return [];
    }

    private SecurityKey? ResolveFromKeyResolver(string keyId)
    {
        if (_keyResolver is null)
        {
            return null;
        }

        string? publicKeyPem;

        try
        {
            publicKeyPem = _keyResolver
                .ResolvePublicKeyPemAsync(keyId, CancellationToken.None)
                .ConfigureAwait(false)
                .GetAwaiter()
                .GetResult();
        }
        catch (Exception ex)
        {
            // A key resolver outage must degrade into a rejected token, never into a failed request.
            _logger.LogError(ex, "The registered key resolver failed while resolving the public key of '{KeyId}'.", keyId);
            return null;
        }

        if (string.IsNullOrWhiteSpace(publicKeyPem))
        {
            _logger.LogWarning("The registered key resolver returned no public key for '{KeyId}'.", keyId);
            return null;
        }

        var validationKey = EcdsaSecurityKeyFactory.CreateValidationKey(publicKeyPem);
        _keyStore.Set(keyId, validationKey);

        _logger.LogDebug("JWT key '{KeyId}' was resolved remotely and cached in the local key store.", keyId);

        return validationKey;
    }
}
