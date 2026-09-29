using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a user account is blocked.
/// Downstream services (e.g., Content) should react by hiding the user's posts and content.
/// </summary>
public record UserBlockedEvent(
    Guid UserId,
    DateTime Timestamp,
    Guid? BlockedBy = null
) : IIntegrationEvent;
