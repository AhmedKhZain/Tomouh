using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a new JWT signing key is generated and activated.
/// </summary>
public record JwtKeyRotatedIntegrationEvent(
    string KeyId,
    string PublicKeyPem
) : IIntegrationEvent;