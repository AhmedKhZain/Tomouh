using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever the user's ability to post comments changes.
/// Downstream services (e.g., Content) should update the user's commenting privileges accordingly.
/// </summary>
public record UserCommentingStatusChangedEvent(
    Guid UserId,
    bool IsCommentingDisabled,
    DateTime Timestamp,
    Guid? ChangedBy = null
) : IIntegrationEvent;
