using Tomouh.Auth.Application.Common;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// The Redis representation of the active signing key. Keeping the identifier, public key,
/// private key and expiry in a single record removes the torn reads that the previous split
/// keys allowed between the key id and its material.
/// </summary>
public sealed record JwtActiveKeyRecord(
    string KeyId,
    string PublicKeyPem,
    string PrivateKeyPem,
    DateTime ExpiresAt)
{
    public JwtKeyMaterial ToMaterial()
        => new(KeyId, PublicKeyPem, PrivateKeyPem, ExpiresAt);
}
