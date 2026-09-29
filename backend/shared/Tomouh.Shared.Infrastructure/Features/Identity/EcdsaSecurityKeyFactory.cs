using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Converts PEM encoded ECDSA keys into the <see cref="SecurityKey"/> instances expected by the
/// JWT stack. Pure cryptographic conversion: no I/O, no configuration, no storage dependency.
/// </summary>
public static class EcdsaSecurityKeyFactory
{
    /// <summary>
    /// Builds a public key used to validate token signatures from an SPKI PEM string.
    /// </summary>
    public static SecurityKey CreateValidationKey(string publicKeyPem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(publicKeyPem);

        return Create(publicKeyPem, includePrivateParameters: false);
    }

    /// <summary>
    /// Builds a key used to sign tokens from a PKCS#8 PEM string.
    /// </summary>
    public static SecurityKey CreateSigningKey(string privateKeyPem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(privateKeyPem);

        return Create(privateKeyPem, includePrivateParameters: true);
    }

    private static SecurityKey Create(string pem, bool includePrivateParameters)
    {
        using var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(pem.ToCharArray());

        // The imported instance is transient: the material is re-imported into a long lived key,
        // and the private parameters are only carried over when the key is meant for signing.
        var parameters = ecdsa.ExportParameters(includePrivateParameters);

        return new ECDsaSecurityKey(ECDsa.Create(parameters));
    }
}
