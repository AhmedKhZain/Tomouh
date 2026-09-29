using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a user account is activated.
/// Downstream services (e.g., Notification) should resume delivering emails and notifications.
/// </summary>
public record UserActivatedEvent(
    Guid UserId,
    DateTime Timestamp,
    Guid? ActivatedBy = null
) : IIntegrationEvent;
