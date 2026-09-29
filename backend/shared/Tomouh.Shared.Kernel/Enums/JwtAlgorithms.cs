namespace Tomouh.Shared.Kernel.Enums;

/// <summary>
/// JWT signing algorithms supported by the identity service, using the JWA (RFC 7518) names.
/// </summary>
public static class JwtAlgorithms
{
    /// <summary>
    /// ECDSA using P-256 and SHA-256. The only algorithm issued by the Auth service.
    /// </summary>
    public const string EcdsaSha256 = "ES256";
}
