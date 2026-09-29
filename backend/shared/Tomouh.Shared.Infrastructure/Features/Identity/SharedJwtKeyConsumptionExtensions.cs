using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tomouh.Shared.Contracts.Auth;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Registers the shared consumer side of JWT key distribution: the Redis to Auth lookup, the
/// first-use lock and the rotation event handler. Call this from every service that validates
/// Auth issued tokens. Auth itself does not use it; it owns the creation side.
/// </summary>
public static class SharedJwtKeyConsumptionExtensions
{
    public static IServiceCollection AddSharedJwtKeyConsumption(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AuthServiceOptions>(
            configuration.GetSection(AuthServiceOptions.SectionName));

        services.Configure<JwtKeyConsumptionOptions>(
            configuration.GetSection($"AuthenticationSettings:{JwtKeyConsumptionOptions.SectionName}"));

        services.TryAddSingleton<JwtPublicKeyCache>();
        services.AddHttpClient<IJwtKeyRemoteSource, AuthHttpJwtKeySource>();
        services.TryAddSingleton<IJwtKeyResolver, JwtKeyConsumer>();

        services.TryAddEnumerable(
            ServiceDescriptor.Transient<INotificationHandler<JwtKeyRotatedIntegrationEvent>, JwtKeyRotatedIntegrationEventHandler>());

        return services;
    }
}
