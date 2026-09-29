using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever a new external OAuth provider login is linked to a user.
/// This event is local to the Auth/Identity flows.
/// </summary>
public record ExternalLoginAddedEvent(
    Guid UserId,
    string Provider,
    string SubjectId,
    DateTime Timestamp
) : IIntegrationEvent;