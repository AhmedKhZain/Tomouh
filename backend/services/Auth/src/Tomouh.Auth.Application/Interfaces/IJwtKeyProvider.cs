using Tomouh.Auth.Domain.Entities;

namespace Tomouh.Auth.Application.Interfaces;

/// <summary>
/// Provides access to the JWT signing keys stored by the identity service.
/// </summary>
public interface IJwtKeyProvider
{
    /// <summary>
    /// Fetches the currently active JWT signing key.
    /// </summary>
    Task<JwtKey?> GetActiveKeyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches a JWT signing key by its key identifier (kid).
    /// </summary>
    Task<JwtKey?> GetByKeyIdAsync(string keyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches all keys that may still be used for signature validation (active or not yet expired).
    /// </summary>
    Task<IReadOnlyList<JwtKey>> GetUsableKeysAsync(CancellationToken cancellationToken = default);
}