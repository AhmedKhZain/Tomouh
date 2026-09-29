using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a previously blocked user account is unblocked.
/// Downstream services should restore the user's previously hidden posts and content.
/// </summary>
public record UserUnblockedEvent(
    Guid UserId,
    DateTime Timestamp,
    Guid? UnblockedBy = null
) : IIntegrationEvent;
