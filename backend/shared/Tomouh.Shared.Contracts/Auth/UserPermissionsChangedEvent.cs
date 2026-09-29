using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a permission is granted to or revoked from a user.
/// This event is cross-service because permissions steer authorization in every service.
/// </summary>
public record UserPermissionsChangedEvent(
    Guid UserId,
    string Permission,
    bool IsGranted,
    DateTime Timestamp,
    Guid? ChangedBy = null
) : IIntegrationEvent;
