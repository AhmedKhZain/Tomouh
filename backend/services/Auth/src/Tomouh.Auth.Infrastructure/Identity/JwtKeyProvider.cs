using Microsoft.Extensions.DependencyInjection;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Domain.Interfaces;

namespace Tomouh.Auth.Infrastructure.Identity;

/// <summary>
/// Resolves JWT signing keys from the Mongo store. Registered as a singleton while the
/// underlying repository is scoped, therefore each call runs inside its own DI scope.
/// </summary>
public class JwtKeyProvider : IJwtKeyProvider
{
    private readonly IServiceScopeFactory _scopeFactory;

    public JwtKeyProvider(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<JwtKey?> GetActiveKeyAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();
        return await repository.GetActiveKeyAsync(cancellationToken);
    }

    public async Task<JwtKey?> GetByKeyIdAsync(string keyId, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();
        return await repository.GetByKeyIdAsync(keyId, cancellationToken);
    }

    public async Task<IReadOnlyList<JwtKey>> GetUsableKeysAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IJwtKeyRepository>();
        return await repository.GetUsableKeysAsync(cancellationToken);
    }
}