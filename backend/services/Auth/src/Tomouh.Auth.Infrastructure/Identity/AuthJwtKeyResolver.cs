using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Auth's own <see cref="IJwtKeyResolver"/>. It delegates to <see cref="IJwtPublicKeyProvider"/>,
/// so signature validation follows the same memory to Redis to database hierarchy as the rest of
/// the service. Auth never needs the HTTP or first-use lock levels because it owns the keys.
/// </summary>
public sealed class AuthJwtKeyResolver : IJwtKeyResolver
{
    private readonly IJwtPublicKeyProvider _publicKeyProvider;

    public AuthJwtKeyResolver(IJwtPublicKeyProvider publicKeyProvider)
    {
        _publicKeyProvider = publicKeyProvider;
    }

    public async Task<string?> ResolvePublicKeyPemAsync(string keyId, CancellationToken cancellationToken = default)
    {
        var key = await _publicKeyProvider.GetPublicKeyAsync(keyId, cancellationToken);

        return key?.PublicKeyPem;
    }
}
