namespace Tomouh.Shared.Kernel.Models;

/// <summary>
/// Describes a public signing key that can be used to validate a JWT signature.
/// </summary>
public sealed record PublicKeyDescriptor(string KeyId, string PublicKeyPem);