using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Auth;

public record UserTokenCreatedEvent(
    Guid UserId,
    string UserEmail,
    string ShowName,
    string PlainToken,
    CommmonTokenType TokenType,
    DateTime ExpiresAt
) : IIntegrationEvent;

public enum CommmonTokenType
{
    TwoFactorAuthentication,
    PasswordReset,
    EmailConfirmation
}
