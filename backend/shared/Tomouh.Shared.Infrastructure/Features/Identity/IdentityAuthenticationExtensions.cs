using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

public static class SharedIdentityServiceExtensions
{
    private const string DefaultJwtSectionPath = "AuthenticationSettings:JwtSettings";

    /// <summary>
    /// Registers JWT Bearer authentication middleware using ECDSA Public Key validation.
    /// When an <see cref="IJwtKeyResolver"/> is registered in the service collection, validation
    /// keys are resolved per request by key identifier (kid). Otherwise a static public_key.pem
    /// file is used as a fallback.
    /// </summary>
    public static IServiceCollection AddSharedJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        string jwtSectionPath = DefaultJwtSectionPath)
    {
        var jwtOptions = configuration.GetSection(jwtSectionPath).Get<JwtOptions>()
            ?? throw new InvalidOperationException($"JwtOptions section '{jwtSectionPath}' is missing or invalid in configuration.");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer();

        var hasKeyResolver = services.Any(d => d.ServiceType == typeof(IJwtKeyResolver));

        if (hasKeyResolver)
        {
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IJwtKeyResolver>((options, keyResolver) =>
                {
                    options.TokenValidationParameters = BuildValidationParameters(jwtOptions);
                    options.TokenValidationParameters.IssuerSigningKeyResolver = (token, securityToken, kid, validationParameters) =>
                    {
                        var descriptors = keyResolver.ResolveKeys(kid);

                        return descriptors
                            .Select(d => BuildValidationKey(d.PublicKeyPem))
                            .ToList();
                    };
                });
        }
        else
        {
            var publicKeyFilePath = Path.Combine(AppContext.BaseDirectory, "public_key.pem");

            if (!File.Exists(publicKeyFilePath))
            {
                throw new FileNotFoundException($"Public Key file not found at: {publicKeyFilePath}. Ensure 'public_key.pem' is set to Copy to Output Directory.");
            }

            var publicKeyPem = File.ReadAllText(publicKeyFilePath);

            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure(options =>
                {
                    options.TokenValidationParameters = BuildValidationParameters(jwtOptions);
                    options.TokenValidationParameters.IssuerSigningKey = BuildValidationKey(publicKeyPem);
                });
        }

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

    private static SecurityKey BuildValidationKey(string publicKeyPem)
    {
        using var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(publicKeyPem.ToCharArray());

        var explicitParams = ecdsa.ExportParameters(false);
        return new ECDsaSecurityKey(ECDsa.Create(explicitParams));
    }
}