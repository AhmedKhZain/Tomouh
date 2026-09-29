using MediatR;
using Microsoft.Extensions.Logging;
using Tomouh.Shared.Contracts.Auth;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Integration event consumer for <see cref="JwtKeyRotatedIntegrationEvent"/>. When a broker is
/// wired up, a rotated key is pushed into the process memory and Redis proactively, so the first
/// request signed with the new key does not need a call to Auth. A service started after the event
/// was delivered still works through <see cref="JwtKeyConsumer"/>.
/// </summary>
public sealed class JwtKeyRotatedIntegrationEventHandler : INotificationHandler<JwtKeyRotatedIntegrationEvent>
{
    private readonly IJwtKeyStore _keyStore;
    private readonly JwtPublicKeyCache _publicKeyCache;
    private readonly ILogger<JwtKeyRotatedIntegrationEventHandler> _logger;

    public JwtKeyRotatedIntegrationEventHandler(
        IJwtKeyStore keyStore,
        JwtPublicKeyCache publicKeyCache,
        ILogger<JwtKeyRotatedIntegrationEventHandler> logger)
    {
        _keyStore = keyStore;
        _publicKeyCache = publicKeyCache;
        _logger = logger;
    }

    public async Task Handle(JwtKeyRotatedIntegrationEvent notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);

        var validationKey = EcdsaSecurityKeyFactory.CreateValidationKey(notification.PublicKeyPem);
        _keyStore.Set(notification.KeyId, validationKey);

        await _publicKeyCache.SetPublicKeyAsync(notification.KeyId, notification.PublicKeyPem, cancellationToken);

        _logger.LogInformation(
            "Cached rotated JWT key '{KeyId}' ({Algorithm}), activated at {ActivatedAt} and valid until {ExpiresAt}.",
            notification.KeyId,
            notification.Algorithm,
            notification.ActivatedAt,
            notification.ExpiresAt);
    }
}
