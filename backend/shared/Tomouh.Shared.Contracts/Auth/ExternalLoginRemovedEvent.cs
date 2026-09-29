using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

/// <summary>
/// Integration event raised whenever an external OAuth provider login is removed from a user.
/// This event is local to the Auth/Identity flows.
/// </summary>
public record ExternalLoginRemovedEvent(
    Guid UserId,
    string Provider,
    string SubjectId,
    DateTime Timestamp
) : IIntegrationEvent;