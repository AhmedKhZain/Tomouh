using Microsoft.IdentityModel.Tokens;

namespace Tomouh.Shared.Kernel.Features.Identity;

/// <summary>
/// Process local cache of the public keys used to validate JWT signatures. Registered as a
/// singleton so every resolved key is reused for the lifetime of the process and signature
/// validation never repeats key resolution work.
/// </summary>
public interface IJwtKeyStore
{
    /// <summary>
    /// Attempts to read a cached validation key.
    /// </summary>
    /// <param name="keyId">The key identifier (kid) taken from the JWT header.</param>
    /// <param name="validationKey">The cached signing key when found.</param>
    /// <returns><c>true</c> when the key is cached; otherwise <c>false</c>.</returns>
    bool TryGet(string keyId, out SecurityKey validationKey);

    /// <summary>
    /// Caches (or replaces) a validation key.
    /// </summary>
    void Set(string keyId, SecurityKey validationKey);

    /// <summary>
    /// Evicts a cached validation key.
    /// </summary>
    /// <returns><c>true</c> when an entry was removed; otherwise <c>false</c>.</returns>
    bool Remove(string keyId);

    /// <summary>
    /// A snapshot of every currently cached key. Used when a token arrives without a kid.
    /// </summary>
    IReadOnlyCollection<SecurityKey> Values { get; }
}
