using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever the Two-Factor Authentication status of a user changes.
/// This event is local to the Auth/Identity flows.
/// </summary>
public record UserTfaStatusChangedEvent(
    Guid UserId,
    bool IsTfaEnabled,
    DateTime Timestamp,
    DateTime? TfaEnabledAt = null
) : IIntegrationEvent;