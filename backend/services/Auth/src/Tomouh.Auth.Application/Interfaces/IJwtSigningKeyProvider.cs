using Tomouh.Auth.Application.Common;

namespace Tomouh.Auth.Application.Interfaces;

/// <summary>
/// Supplies the active signing key to the token generator. This is the only Auth contract that
/// exposes private key material, which is why it is kept separate from the public key contract.
/// </summary>
public interface IJwtSigningKeyProvider
{
    /// <summary>
    /// Fetches the key currently used to sign tokens, including its private key.
    /// </summary>
    Task<JwtKeyMaterial?> GetActiveSigningKeyAsync(CancellationToken cancellationToken = default);
}
