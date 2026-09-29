using Tomouh.Auth.Domain.Entities;

namespace Tomouh.Auth.Application.Interfaces;

public interface IJwtKeyRepository
{
    /// <summary>
    /// Fetches a JWT signing key by its unique identifier.
    /// </summary>
    Task<JwtKey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches a JWT signing key by its key identifier (kid) embedded in token headers.
    /// </summary>
    Task<JwtKey?> GetByKeyIdAsync(string keyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the currently active JWT signing key.
    /// </summary>
    Task<JwtKey?> GetActiveKeyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches all keys that may still be used for signature validation (active or not yet expired).
    /// </summary>
    Task<IReadOnlyList<JwtKey>> GetUsableKeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new JWT signing key.
    /// </summary>
    Task AddAsync(JwtKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing JWT signing key.
    /// </summary>
    Task UpdateAsync(JwtKey key, CancellationToken cancellationToken = default);
}