using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Features.Identity;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

public static class SharedIdentityServiceExtensions
{
    private const string DefaultJwtSectionPath = "AuthenticationSettings:JwtSettings";

    /// <summary>
    /// Registers JWT Bearer authentication middleware using ECDSA public key validation.
    /// Validation keys are resolved per request through a two level strategy: the singleton
    /// <see cref="IJwtKeyStore"/> is consulted first, and the optional <see cref="IJwtKeyResolver"/>
    /// registered by the service acts as a fallback. Consumers should register
    /// <see cref="SharedJwtKeyConsumptionExtensions.AddSharedJwtKeyConsumption"/> to obtain one.
    /// </summary>
    /// <remarks>
    /// The key resolver is resolved lazily from the service provider, so it may be registered
    /// before or after this call.
    /// </remarks>
    public static IServiceCollection AddSharedJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        string jwtSectionPath = DefaultJwtSectionPath)
    {
        var jwtOptions = configuration.GetSection(jwtSectionPath).Get<JwtOptions>()
            ?? throw new InvalidOperationException($"JwtOptions section '{jwtSectionPath}' is missing or invalid in configuration.");

        services.AddSingleton<IJwtKeyStore, JwtKeyStore>();
        services.AddSingleton(sp => new JwtSignatureKeyResolver(
            sp.GetRequiredService<IJwtKeyStore>(),
            sp.GetService<IJwtKeyResolver>(),
            sp.GetRequiredService<ILogger<JwtSignatureKeyResolver>>()));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<JwtSignatureKeyResolver>((options, keyResolver) =>
            {
                options.TokenValidationParameters = BuildValidationParameters(jwtOptions);
                options.TokenValidationParameters.IssuerSigningKeyResolver =
                    (_, _, kid, _) => keyResolver.Resolve(kid);
            });

        return services;
    }

    /// <summary>
    /// Registers shared CurrentUserProvider and scoped CurrentUser instance.
    /// </summary>
    public static IServiceCollection AddSharedCurrentUserProvider(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
        services.AddScoped<CurrentUser>(sp => sp.GetRequiredService<ICurrentUserProvider>().GetCurrentUser());

        return services;
    }

    private static TokenValidationParameters BuildValidationParameters(JwtOptions jwtOptions)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    }
}
