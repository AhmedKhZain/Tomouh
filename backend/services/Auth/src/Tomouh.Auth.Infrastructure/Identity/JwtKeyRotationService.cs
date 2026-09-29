using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Infrastructure.Options;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Features.Identity;
using Tomouh.Shared.Kernel.Outbox;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// The single place that knows how to create and activate a new JWT signing key. The background
/// worker only owns the timer; this service owns the lock, the validity decision, persistence,
/// the cache refresh and the outbox write.
/// </summary>
public sealed class JwtKeyRotationService
{
    private readonly JwtKeyRotationOptions _options;
    private readonly ICacheService _cacheService;
    private readonly JwtSigningKeyCache _memoryCache;
    private readonly AuthJwtActiveKeyCache _distributedCache;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JwtKeyRotationService> _logger;

    public JwtKeyRotationService(
        IOptions<JwtKeyRotationOptions> options,
        ICacheService cacheService,
        JwtSigningKeyCache memoryCache,
        AuthJwtActiveKeyCache distributedCache,
        IServiceScopeFactory scopeFactory,
        ILogger<JwtKeyRotationService> logger)
    {
        _options = options.Value;
        _cacheService = cacheService;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task RotateIfNeededAsync(CancellationToken cancellationToken)
    {
        if (!_options.Enabled)
        {
            return;
        }

        await using var lockHandle = await _cacheService.AcquireLockAsync(
            JwtKeyCacheKeys.RotationLock,
            TimeSpan.FromSeconds(_options.LockTimeoutInSeconds),
            cancellationToken);

        if (lockHandle is null)
        {
            _logger.LogDebug("JWT key rotation lock is held by another instance. Skipping this cycle.");
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var notificationLogRepository = scope.ServiceProvider.GetRequiredService<INotificationLogRepository>();

        // Transactions are intentionally disabled for now: the Mongo transaction setup is still
        // being stabilized elsewhere. Re-enable these two calls once that work is finished.
        // await unitOfWork.StartTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var renewAfter = now.AddDays(_options.RotationGracePeriodInDays);

        var activeKey = await repository.GetActiveKeyAsync(cancellationToken);
        if (activeKey is not null && activeKey.ExpiresAt > renewAfter)
        {
            _logger.LogInformation(
                "The active JWT signing key '{KeyId}' is valid until {ExpiresAt}. No rotation required.",
                activeKey.KeyId,
                activeKey.ExpiresAt);

            return;
        }

        if (activeKey is not null)
        {
            activeKey.Deactivate();
            await repository.UpdateAsync(activeKey, cancellationToken);

            _logger.LogInformation("Active JWT signing key '{KeyId}' has been deactivated.", activeKey.KeyId);
        }

        var keyId = await GenerateUniqueKeyIdAsync(repository, cancellationToken);
        var newKey = JwtKey.Create(keyId, TimeSpan.FromDays(_options.KeyLifetimeInDays));

        await repository.AddAsync(newKey, cancellationToken);

        _logger.LogInformation(
            "New JWT signing key '{KeyId}' generated, activated and persisted.",
            newKey.KeyId);

        var material = new JwtKeyMaterial(
            newKey.KeyId,
            newKey.PublicKeyPem,
            newKey.PrivateKeyPem,
            newKey.ExpiresAt);

        // Publish locally first: signing must keep working even if Redis is temporarily down.
        _memoryCache.Set(material);

        try
        {
            await _distributedCache.SetActiveKeyAsync(material, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Could not publish the active JWT signing key '{KeyId}' to Redis. It remains available through the local cache and MongoDB.",
                newKey.KeyId);
        }

        await WriteOutboxAsync(unitOfWork, notificationLogRepository, newKey.KeyId, cancellationToken);

        // await unitOfWork.CommitTransactionAsync(cancellationToken);
    }

    /// <summary>
    /// Appends the rotation integration events to the outbox. No broker is contacted here: the
    /// outbox dispatcher is responsible for delivery once the event bus is in place.
    /// </summary>
    private async Task WriteOutboxAsync(
        IUnitOfWork unitOfWork,
        INotificationLogRepository notificationLogRepository,
        string keyId,
        CancellationToken cancellationToken)
    {
        var integrationEvents = unitOfWork.CollectIntegrationEvents();
        if (integrationEvents.Count == 0)
        {
            return;
        }

        var outboxEvents = integrationEvents
            .Select(integrationEvent => new EventOutbox(integrationEvent, null))
            .ToList();

        await notificationLogRepository.InsertAsync(outboxEvents, cancellationToken);

        _logger.LogInformation("JWT key rotation integration event for key '{KeyId}' written to the outbox.", keyId);
    }

    private static async Task<string> GenerateUniqueKeyIdAsync(IJwtKeyRepository repository, CancellationToken cancellationToken)
    {
        var candidate = $"kid-{DateTime.UtcNow:yyyy-MM-dd}";

        if (await repository.GetByKeyIdAsync(candidate, cancellationToken) is null)
        {
            return candidate;
        }

        var suffix = Guid.NewGuid().ToString("N")[..6];
        return $"{candidate}-{suffix}";
    }
}
