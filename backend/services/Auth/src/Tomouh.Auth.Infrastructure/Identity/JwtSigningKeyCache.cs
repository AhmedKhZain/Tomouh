using Tomouh.Auth.Application.Common;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// The first level of the signing key lookup hierarchy: the active key kept in the process heap.
/// It removes both the network hop and the database round trip from the token issuance path after
/// the first read of a rotation cycle. Reference assignment is atomic, so reads stay lock free.
/// </summary>
public sealed class JwtSigningKeyCache
{
    private JwtKeyMaterial? _activeKey;

    /// <summary>
    /// The cached active key, or <c>null</c> when this process has not read one yet.
    /// </summary>
    public JwtKeyMaterial? Current => Volatile.Read(ref _activeKey);

    /// <summary>
    /// Caches the active key.
    /// </summary>
    public void Set(JwtKeyMaterial key)
    {
        ArgumentNullException.ThrowIfNull(key);

        Volatile.Write(ref _activeKey, key);
    }

    /// <summary>
    /// Drops the cached key, forcing the next read to fall through to the next hierarchy level.
    /// </summary>
    public void Clear()
    {
        Volatile.Write(ref _activeKey, null);
    }
}
