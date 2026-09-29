using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a new JWT signing key is generated and activated.
/// Consuming services persist the public key in their local key store so signature validation
/// never has to reach the Auth service.
/// </summary>
/// <param name="KeyId">The key identifier (kid) written into the JWT header.</param>
/// <param name="PublicKeyPem">The public key in SubjectPublicKeyInfo (SPKI) PEM format.</param>
/// <param name="Algorithm">The signing algorithm the key is intended for (e.g. ES256).</param>
/// <param name="ActivatedAt">The UTC timestamp at which the key became the active signing key.</param>
/// <param name="ExpiresAt">The UTC timestamp after which the key must no longer be trusted.</param>
public record JwtKeyRotatedIntegrationEvent(
    string KeyId,
    string PublicKeyPem,
    string Algorithm,
    DateTime ActivatedAt,
    DateTime ExpiresAt
) : IIntegrationEvent;
