namespace Tomouh.Auth.Application.Common;

/// <summary>
/// Read model of a JWT signing key handed to the token generator and the public key endpoints.
/// Keeping a dedicated material type avoids leaking the persisted aggregate (and its private key
/// in every projection) to the outside.
/// </summary>
/// <param name="KeyId">The key identifier (kid) written into the JWT header.</param>
/// <param name="PublicKeyPem">The public key in SubjectPublicKeyInfo (SPKI) PEM format.</param>
/// <param name="PrivateKeyPem">The private key in PKCS#8 PEM format. Only populated for the active signing key.</param>
/// <param name="ExpiresAt">When the key stops being trusted. <c>null</c> when the material was served from a cache that carries no expiry metadata.</param>
public sealed record JwtKeyMaterial(
    string KeyId,
    string PublicKeyPem,
    string? PrivateKeyPem = null,
    DateTime? ExpiresAt = null)
{
    /// <summary>
    /// Whether the material is complete enough to sign tokens.
    /// </summary>
    public bool CanSign => !string.IsNullOrWhiteSpace(PrivateKeyPem);
}
