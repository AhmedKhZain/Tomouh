using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

public record UserDataUpdated(
    Guid UserId,
    string Email,
    string ShowName,
    string FirstName,
    string LastName
) : IIntegrationEvent;
