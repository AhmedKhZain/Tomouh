using MongoDB.Driver;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Infrastructure.Persistence.Contexts;

namespace Tomouh.Auth.Infrastructure.Persistence.Repositories;

public class JwtKeyRepository : IJwtKeyRepository
{
    private readonly AuthContext _context;

    public JwtKeyRepository(AuthContext context)
    {
        _context = context;
    }

    public async Task<JwtKey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<JwtKey>.Filter.Eq(k => k.Id, id);
        return await _context.FirstOrDefaultAsync(_context.JwtKeys, filter, cancellationToken: cancellationToken);
    }

    public async Task<JwtKey?> GetByKeyIdAsync(string keyId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<JwtKey>.Filter.Eq(k => k.KeyId, keyId);
        return await _context.FirstOrDefaultAsync(_context.JwtKeys, filter, cancellationToken: cancellationToken);
    }

    public async Task<JwtKey?> GetActiveKeyAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<JwtKey>.Filter.Eq(k => k.IsActive, true);
        return await _context.FirstOrDefaultAsync(_context.JwtKeys, filter, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<JwtKey>> GetUsableKeysAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        Func<IQueryable<JwtKey>, IQueryable<JwtKey>> queryBuilder = q =>
            q.Where(k => k.IsActive || k.ExpiresAt > now);

        return await _context.FindWithLinqAsync(
            _context.JwtKeys,
            queryBuilder,
            track: false,
            cancellationToken: cancellationToken);
    }

    public async Task AddAsync(JwtKey key, CancellationToken cancellationToken = default)
    {
        await _context.InsertOneAsync(_context.JwtKeys, key, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(JwtKey key, CancellationToken cancellationToken = default)
    {
        var filter = Builders<JwtKey>.Filter.Eq(k => k.Id, key.Id);
        await _context.ReplaceAsync(_context.JwtKeys, filter, key, cancellationToken: cancellationToken);
    }
}