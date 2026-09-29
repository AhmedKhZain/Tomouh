using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Interfaces;
using Tomouh.Auth.Infrastructure.ExternalAuth;
using Tomouh.Auth.Infrastructure.Identity;
using Tomouh.Auth.Infrastructure.JsonConverters;
using Tomouh.Auth.Infrastructure.Options;
using Tomouh.Auth.Infrastructure.Persistence.Contexts;
using Tomouh.Auth.Infrastructure.Persistence.Repositories;
using Tomouh.Shared.Infrastructure.Features.Cache;
using Tomouh.Shared.Infrastructure.Features.Email;
using Tomouh.Shared.Infrastructure.Features.Identity;
using Tomouh.Shared.Infrastructure.Features.Persistence;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Features.Identity;

namespace Tomouh.Auth.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Single Entry Point to register all Auth Service infrastructure dependencies.
    /// </summary>
    public static IServiceCollection AddAuthInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        InfrastructureJsonRegistry.RegisterConverters();

        services.Configure<AuthenticationOptions>(
            configuration.GetSection($"AuthenticationSettings:{AuthenticationOptions.SectionName}"));

        services
            .AddAuthDatabases(configuration)
            .AddAuthRepositories()
            .AddExternalAuthProviders(configuration)
            .AddHashers(configuration)
            .AddJwtSigningKey(configuration)
            .AddKeyRotation()
            .AddSharedInfrastructure(configuration);

        return services;
    }

    private static IServiceCollection AddAuthDatabases(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddLocalNoSqlUnitOfWorkImplementation<AuthContext>(configuration);


        return services;
    }

    private static IServiceCollection AddAuthRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserTokenRepository, UserTokenRepository>();
        services.AddScoped<IJwtKeyRepository, JwtKeyRepository>();
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();

        return services;
    }

    private static IServiceCollection AddExternalAuthProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ExternalAuthSettings>(
            configuration.GetSection($"AuthenticationSettings:{ExternalAuthSettings.SectionName}"));

        services.AddHttpClient("GitHubAuth");

        services.AddTransient<IExternalAuthProviderStrategy, GoogleAuthProviderStrategy>();
        services.AddTransient<IExternalAuthProviderStrategy, GitHubAuthProviderStrategy>();
        services.AddTransient<IExternalAuthProviderStrategy, MicrosoftAuthProviderStrategy>();

        services.AddSingleton<IExternalAuthProviderFactory, ExternalAuthProviderFactory>();

        return services;
    }

    private static IServiceCollection AddHashers(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<LocalPasswordOptions>(
            configuration.GetSection("AuthenticationSettings:PasswordSettings"));

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenHasher, TokenHasher>();

        return services;
    }

    private static IServiceCollection AddJwtSigningKey(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(
            configuration.GetSection("AuthenticationSettings:JwtSettings"));

        services.Configure<JwtKeyRotationOptions>(
            configuration.GetSection($"AuthenticationSettings:{JwtKeyRotationOptions.SectionName}"));

        // Level 1: process memory. Level 2: Redis. Level 3: MongoDB through IJwtKeyRepository.
        services.AddSingleton<JwtSigningKeyCache>();
        services.AddSingleton<AuthJwtActiveKeyCache>();

        // Key creation side, owned by Auth only.
        services.AddSingleton<JwtKeyRotationService>();

        // Key consumption side. Auth validates through its own provider (memory to Redis to Mongo)
        // and never goes through the shared HTTP consumer.
        services.AddSingleton<IJwtSigningKeyProvider, JwtSigningKeyProvider>();
        services.AddSingleton<IJwtPublicKeyProvider, JwtPublicKeyProvider>();
        services.AddSingleton<IJwtKeyResolver, AuthJwtKeyResolver>();

        services.AddScoped<IJwtGenerator, JwtGenerator>();

        return services;
    }

    private static IServiceCollection AddKeyRotation(this IServiceCollection services)
    {
        services.AddHostedService<JwtKeyRotationBackgroundService>();

        return services;
    }

    private static IServiceCollection AddSharedInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCaching(configuration);
        services.AddEmailServices(configuration);
        services.AddSharedCurrentUserProvider();
        services.AddSharedJwtAuthentication(configuration);

        return services;
    }
}