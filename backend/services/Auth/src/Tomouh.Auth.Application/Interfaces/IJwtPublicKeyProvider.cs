using Tomouh.Auth.Application.Common;

namespace Tomouh.Auth.Application.Interfaces;

/// <summary>
/// Supplies public key material to the key endpoints and to Auth's own signature validation.
/// Implementations must never populate <see cref="JwtKeyMaterial.PrivateKeyPem"/>.
/// </summary>
public interface IJwtPublicKeyProvider
{
    /// <summary>
    /// Fetches the public half of the currently active signing key.
    /// </summary>
    Task<JwtKeyMaterial?> GetActivePublicKeyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the public half of a key by its key identifier (kid).
    /// </summary>
    Task<JwtKeyMaterial?> GetPublicKeyAsync(string keyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches every public key that may still validate a signature, active or not yet expired.
    /// </summary>
    Task<IReadOnlyList<JwtKeyMaterial>> GetUsablePublicKeysAsync(CancellationToken cancellationToken = default);
}
