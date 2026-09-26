using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

public record UserCreatedEvent(Guid UserId, string Email, string ShowName, string FullName) : IIntegrationEvent;
