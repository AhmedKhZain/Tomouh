namespace Tomouh.Shared.Kernel.Features.Identity;

/// <summary>
/// Fetches a public signing key from the Auth service. The HTTP implementation is used today;
/// a gRPC implementation can be added later without touching the consumer ordering logic.
/// </summary>
public interface IJwtKeyRemoteSource
{
    /// <summary>
    /// Fetches the PEM encoded public key registered under the given key identifier.
    /// </summary>
    /// <returns>The public key in PEM format, or <c>null</c> when the Auth service does not know it.</returns>
    Task<string?> FetchPublicKeyPemAsync(string keyId, CancellationToken cancellationToken = default);
}
