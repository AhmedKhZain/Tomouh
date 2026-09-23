using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Domain.Interfaces;
using Tomouh.Auth.Infrastructure.Options;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Outbox;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Periodically generates and activates new JWT signing keys. A distributed lock acquired via
/// <see cref="ICacheService"/> guarantees that only one instance rotates the keys at a time,
/// and the rotation outcome is published as an integration event to the outbox.
/// </summary>
public class JwtKeyRotationBackgroundService : BackgroundService
{
    private readonly JwtKeyRotationOptions _options;
    private readonly ICacheService _cacheService;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JwtKeyRotationBackgroundService> _logger;

    public JwtKeyRotationBackgroundService(
        IOptions<JwtKeyRotationOptions> options,
        ICacheService cacheService,
        IServiceScopeFactory scopeFactory,
        ILogger<JwtKeyRotationBackgroundService> logger)
    {
        _options = options.Value;
        _cacheService = cacheService;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var checkInterval = TimeSpan.FromMinutes(_options.CheckIntervalInMinutes);

        try
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RotateIfNeededAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "JWT key rotation attempt failed.");
            }

            try
            {
                await Task.Delay(checkInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task RotateIfNeededAsync(CancellationToken cancellationToken)
    {
        if (!_options.Enabled)
        {
            return;
        }

        var lockExpiry = TimeSpan.FromSeconds(_options.LockTimeoutInSeconds);

        await using var lockHandle = await _cacheService.AcquireLockAsync(_options.LockKey, lockExpiry, cancellationToken);
        if (lockHandle is null)
        {
            _logger.LogDebug("JWT key rotation lock is held by another instance. Skipping this cycle.");
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var notificationLogRepository = scope.ServiceProvider.GetRequiredService<INotificationLogRepository>();

        var activeKey = await repository.GetActiveKeyAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var gracePeriod = TimeSpan.FromDays(_options.RotationGracePeriodInDays);

        if (activeKey is not null && activeKey.ExpiresAt > now.Add(gracePeriod))
        {
            _logger.LogInformation("Active JWT signing key '{KeyId}' is still valid. No rotation required.", activeKey.KeyId);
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

        _logger.LogInformation("New JWT signing key '{KeyId}' generated and activated.", newKey.KeyId);

        var integrationEvents = unitOfWork.CollectIntegrationEvents();
        if (integrationEvents.Count > 0)
        {
            var outboxEvents = integrationEvents
                .Select(e => new EventOutbox(e, null))
                .ToList();

            await notificationLogRepository.InsertAsync(outboxEvents, cancellationToken);

            _logger.LogInformation("JWT key rotation integration event for key '{KeyId}' published to the outbox.", newKey.KeyId);
        }
    }

    private static async Task<string> GenerateUniqueKeyIdAsync(IJwtKeyRepository repository, CancellationToken cancellationToken)
    {
        var candidate = $"kid-{DateTime.UtcNow:yyyy-MM}";

        if (await repository.GetByKeyIdAsync(candidate, cancellationToken) is null)
        {
            return candidate;
        }

        var suffix = Guid.NewGuid().ToString("N")[..6];
        return $"{candidate}-{suffix}";
    }
}