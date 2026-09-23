using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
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
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features;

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

        var mongoClient = new MongoClient(configuration.GetConnectionString("MongoDb"));

        var databaseName = configuration["MongoDb:DatabaseName"];
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            databaseName = "TomouhAuth";
        }

        var jwtKeyResolver = new JwtKeyResolver(mongoClient, databaseName);

        services
            .AddAuthDatabases(mongoClient, databaseName)
            .AddAuthRepositories()
            .AddExternalAuthProviders(configuration)
            .AddPasswordAndTokenHashing(configuration)
            .AddJwtSigningKey(configuration)
            .AddKeyRotation()
            .AddSharedInfrastructure(configuration, jwtKeyResolver);

        return services;
    }

    private static IServiceCollection AddAuthDatabases(
        this IServiceCollection services,
        IMongoClient mongoClient,
        string databaseName)
    {
        services.AddSingleton<IMongoClient>(mongoClient);

        services.AddScoped<IMongoDatabase>(sp =>
        {
            return mongoClient.GetDatabase(databaseName);
        });

        services.AddScoped<AuthContext>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AuthContext>());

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

    private static IServiceCollection AddPasswordAndTokenHashing(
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

        services.AddSingleton<IJwtKeyProvider, JwtKeyProvider>();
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
        IConfiguration configuration,
        IJwtKeyResolver jwtKeyResolver)
    {
        services.AddCaching(configuration);
        services.AddEmailServices(configuration);
        services.AddSharedCurrentUserProvider();
        services.AddSharedJwtAuthentication(configuration, keyResolver: jwtKeyResolver);

        return services;
    }
}