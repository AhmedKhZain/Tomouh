namespace Tomouh.Shared.Kernel.Features.Identity;

/// <summary>
/// The distributed cache keys shared by the Auth service (producer) and every consuming service.
/// Keeping the contract in one place is what allows a consumer to reuse the keys written by Auth
/// without knowing how the values are produced.
/// </summary>
public static class JwtKeyCacheKeys
{
    /// <summary>
    /// The single record holding the active signing key (identifier, public key, private key and
    /// expiry). Written by Auth only; one record avoids torn reads between the key id and its
    /// material.
    /// </summary>
    public const string ActiveKey = "auth:jwt:active-key";

    /// <summary>
    /// Prefix of the per key public key entries, one entry per key identifier.
    /// </summary>
    public const string PublicKeyPrefix = "auth:jwt:public-key:";

    /// <summary>
    /// The distributed lock held by Auth while it rotates the signing key.
    /// </summary>
    public const string RotationLock = "auth:jwt:rotation-lock";

    /// <summary>
    /// Prefix of the first-use lock a consumer holds while it fetches a public key from Auth.
    /// </summary>
    public const string FetchLockPrefix = "auth:jwt:fetch-lock:";

    /// <summary>
    /// Builds the cache key holding the public key of a specific key identifier.
    /// </summary>
    public static string PublicKey(string keyId) => $"{PublicKeyPrefix}{keyId}";

    /// <summary>
    /// Builds the first-use lock key used while fetching the public key of a specific key.
    /// </summary>
    public static string FetchLock(string keyId) => $"{FetchLockPrefix}{keyId}";
}
