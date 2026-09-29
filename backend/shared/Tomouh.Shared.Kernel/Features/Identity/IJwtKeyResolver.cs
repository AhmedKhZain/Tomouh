namespace Tomouh.Shared.Kernel.Features.Identity;

/// <summary>
/// Resolves the public key of a JWT signing key by its key identifier (kid).
/// Implementations live in the consuming service (Mongo/Redis cache, HTTP call to the Auth
/// service) and must stay free of any dependency from this assembly, which keeps the shared
/// infrastructure decoupled from specific databases.
/// </summary>
public interface IJwtKeyResolver
{
    /// <summary>
    /// Resolves the PEM encoded public key registered under the given key identifier.
    /// </summary>
    /// <param name="keyId">The key identifier (kid) taken from the JWT header.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The public key in PEM format, or <c>null</c> when the key is unknown.</returns>
    Task<string?> ResolvePublicKeyPemAsync(string keyId, CancellationToken cancellationToken = default);
}
