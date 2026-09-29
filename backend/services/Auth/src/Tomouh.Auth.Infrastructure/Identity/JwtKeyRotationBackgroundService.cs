using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tomouh.Auth.Infrastructure.Options;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Owns the rotation timer only. The key creation logic lives in
/// <see cref="JwtKeyRotationService"/> so it can be reasoned about and tested without a host.
/// </summary>
public class JwtKeyRotationBackgroundService : BackgroundService
{
    private readonly JwtKeyRotationOptions _options;
    private readonly JwtKeyRotationService _rotationService;
    private readonly ILogger<JwtKeyRotationBackgroundService> _logger;

    public JwtKeyRotationBackgroundService(
        IOptions<JwtKeyRotationOptions> options,
        JwtKeyRotationService rotationService,
        ILogger<JwtKeyRotationBackgroundService> logger)
    {
        _options = options.Value;
        _rotationService = rotationService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var checkInterval = TimeSpan.FromMinutes(_options.CheckIntervalInMinutes);

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _rotationService.RotateIfNeededAsync(stoppingToken);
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
}
