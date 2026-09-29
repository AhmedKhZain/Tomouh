using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a user account is deactivated.
/// Downstream services (e.g., Notification) should stop delivering emails and notifications.
/// </summary>
public record UserDeactivatedEvent(
    Guid UserId,
    DateTime Timestamp,
    Guid? DeactivatedBy = null
) : IIntegrationEvent;
