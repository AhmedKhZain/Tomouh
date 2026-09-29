using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Default <see cref="IJwtKeyStore"/> implementation backed by a <see cref="ConcurrentDictionary{TKey,TValue}"/>,
/// which keeps concurrent reads and writes safe without locking the request path.
/// </summary>
public sealed class JwtKeyStore : IJwtKeyStore
{
    private readonly ConcurrentDictionary<string, SecurityKey> _keys = new(StringComparer.Ordinal);

    public IReadOnlyCollection<SecurityKey> Values => _keys.Values.ToArray();

    public bool TryGet(string keyId, out SecurityKey validationKey)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            validationKey = null!;
            return false;
        }

        return _keys.TryGetValue(keyId, out validationKey!);
    }

    public void Set(string keyId, SecurityKey validationKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyId);
        ArgumentNullException.ThrowIfNull(validationKey);

        _keys[keyId] = validationKey;
    }

    public bool Remove(string keyId)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return false;
        }

        return _keys.TryRemove(keyId, out _);
    }
}
