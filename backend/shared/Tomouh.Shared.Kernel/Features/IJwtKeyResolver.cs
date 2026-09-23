using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Shared.Kernel.Features;

/// <summary>
/// Defines the contract for resolving the public keys available to validate a JWT signature.
/// </summary>
public interface IJwtKeyResolver
{
    /// <summary>
    /// Resolves the non-expired public keys, optionally filtered by the key identifier embedded in the token header.
    /// </summary>
    /// <param name="kid">The key identifier from the JWT header. Null when the token does not carry one.</param>
    /// <returns>The matching public key descriptors.</returns>
    IReadOnlyList<PublicKeyDescriptor> ResolveKeys(string? kid);
}