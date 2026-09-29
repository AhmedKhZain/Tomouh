using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System.Linq.Expressions;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Auth.Infrastructure.Persistence.Contexts;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthContext _context;

    public UserRepository(AuthContext context)
    {
        _context = context;
    }

    private Func<IQueryable<User>, IQueryable<User>> BuildQuery(
            string? searchTerm,
            string? email,
            Dictionary<string, string>? metadataFilters,
            IEnumerable<Guid>? ids,
            DateTime? joinedAfter,
            DateTime? joinedBefore)
    {
        return q =>
        {
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.ToLower();
                q = q.Where(u =>
                    u.Name.FirstName.ToLower().Contains(search) ||
                    u.Name.LastName.ToLower().Contains(search) ||
                    u.MainEmail.Email.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                q = q.Where(u => u.MainEmail.Email == email);
            }

            if (ids is not null && ids.Any())
            {
                q = q.Where(u => ids.Contains(u.Id));
            }

            if (joinedAfter.HasValue)
            {
                q = q.Where(u => u.CreatedAt >= joinedAfter.Value);
            }

            if (joinedBefore.HasValue)
            {
                q = q.Where(u => u.CreatedAt <= joinedBefore.Value);
            }

            if (metadataFilters is not null && metadataFilters.Any())
            {
                foreach (var filter in metadataFilters)
                {
                    var keySearch = filter.Key.ToLower();
                    var valSearch = filter.Value;

                    q = q.Where(u => u.Metadata.Any(m =>
                        m.Key.ToLower().Contains(keySearch) &&
                        m.Value == valSearch));
                }
            }

            return q;
        };
    }

    public async Task<PagedResult<User>> GetPagedAsync(
        string? searchTerm = null,
        string? email = null,
        Dictionary<string, string>? metadataFilters = null,
        IEnumerable<Guid>? ids = null,
        DateTime? joinedAfter = null,
        DateTime? joinedBefore = null,
        int pageIndex = 0,
        int pageSize = 12,
        bool track = true,
        CancellationToken cancellationToken = default)
    {
        var queryBuilder = BuildQuery(searchTerm, email, metadataFilters, ids, joinedAfter, joinedBefore);

        var (items, totalCount) = await _context.GetPagedWithLinqAsync(
            _context.Users,
            queryBuilder,
            pageIndex,
            pageSize,
            countFilter: null,
            track: track,
            cancellationToken: cancellationToken);

        return new PagedResult<User>(items, totalCount);
    }

    public async Task<PagedResult<UserPublicResult>> GetPagedUsersPublicResultAsync(
        string? searchTerm = null,
        string? email = null,
        Dictionary<string, string>? metadataFilters = null,
        IEnumerable<Guid>? ids = null,
        DateTime? joinedAfter = null,
        DateTime? joinedBefore = null,
        bool canReadPrivateMetadata = false,
        int pageIndex = 0,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var queryBuilder = BuildQuery(searchTerm, email, metadataFilters, ids, joinedAfter, joinedBefore);

        var (items, totalCount) = await _context.GetPagedWithLinqAsync(
            _context.Users,
            queryBuilder,
            pageIndex,
            pageSize,
            countFilter: null,
            track: false,
            cancellationToken: cancellationToken);

        var projectedItems = items.Select(u => new UserPublicResult
        {
            Id = u.Id,
            ShowName = canReadPrivateMetadata || u.IsFieldPublic(AccountFields.ShowName)
                ? u.ShowName
                : null,
            FullName = (canReadPrivateMetadata
                        || (u.IsFieldPublic(AccountFields.FirstName) && u.IsFieldPublic(AccountFields.LastName)))
                ? u.FullName
                : null,
            Email = canReadPrivateMetadata || u.IsFieldPublic(AccountFields.Email)
                ? u.MainEmail.Email
                : null,
            ProfilePhotoPath = canReadPrivateMetadata || u.IsFieldPublic(AccountFields.ProfilePhotoPath)
                ? u.ProfilePhotoPath
                : null,
            IsActive = u.Status.IsActive,
            IsBlocked = u.Status.IsBlocked,
            IsCommentingDisabled = u.Status.IsCommentingDisabled,
            CreatedAt = u.CreatedAt,
            Roles = u.Roles.Select(r => r.Name).ToList(),
            Metadata = canReadPrivateMetadata
                ? u.Metadata.ToHashSet()
                : u.Metadata.Where(m => m.IsPublic).ToHashSet()
        }).ToList();

        return new PagedResult<UserPublicResult>(projectedItems, totalCount);
    }

    public async Task<List<User>> GetListAsync(
        string? searchTerm = null,
        string? email = null,
        Dictionary<string, string>? metadataFilters = null,
        IEnumerable<Guid>? ids = null,
        DateTime? joinedAfter = null,
        DateTime? joinedBefore = null,
        int pageIndex = 0,
        int pageSize = 12,
        bool track = true,
        CancellationToken cancellationToken = default)
    {
        var queryBuilder = BuildQuery(searchTerm, email, metadataFilters, ids, joinedAfter, joinedBefore);

        return await _context.FindWithLinqAsync(
            _context.Users,
            queryBuilder,
            track: track,
            cancellationToken: cancellationToken);
    }

    public async Task<List<TModel>> GetProjectedListAsync<TModel>(
        Expression<Func<User, TModel>> selector,
        string? searchTerm = null,
        string? email = null,
        Dictionary<string, string>? metadataFilters = null,
        IEnumerable<Guid>? ids = null,
        DateTime? joinedAfter = null,
        DateTime? joinedBefore = null,
        int pageIndex = 0,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var queryBuilder = BuildQuery(searchTerm, email, metadataFilters, ids, joinedAfter, joinedBefore);

        var queryable = _context.Users.AsQueryable();
        var query = queryBuilder(queryable);

        return await query.Select(selector).Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);
    }
    public async Task<PagedResult<TModel>> GetProjectedPagedListAsync<TModel>(
        Expression<Func<User, TModel>> selector,
        string? searchTerm = null,
        string? email = null,
        Dictionary<string, string>? metadataFilters = null,
        IEnumerable<Guid>? ids = null,
        DateTime? joinedAfter = null,
        DateTime? joinedBefore = null,
        int pageIndex = 0,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var baseQueryBuilder = BuildQuery(searchTerm, email, metadataFilters, ids, joinedAfter, joinedBefore);

        Func<IQueryable<User>, IQueryable<TModel>> projectedQueryBuilder = q => baseQueryBuilder(q).Select(selector);

        var (items, totalCount) = await _context.GetPagedWithLinqAsync(
            _context.Users,
            projectedQueryBuilder,
            pageIndex,
            pageSize,
            countFilter: null,
            track: false,
            cancellationToken: cancellationToken);

        return new PagedResult<TModel>(items, totalCount);
    }

    public async Task<User?> GetByIdAsync(Guid id, bool track = true, CancellationToken cancellationToken = default)
    {
        var filter = Builders<User>.Filter.Eq(u => u.Id, id);
        return await _context.FirstOrDefaultAsync(_context.Users, filter, track: track, cancellationToken: cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, bool track = true, CancellationToken cancellationToken = default)
    {
        var filter = Builders<User>.Filter.Eq(u => u.MainEmail.Email, email);
        return await _context.FirstOrDefaultAsync(_context.Users, filter, track: track, cancellationToken: cancellationToken);
    }

    public async Task<User?> GetByProviderSubjectIdAsync(string provider, object subjectId, bool track = true, CancellationToken cancellationToken = default)
    {
        var subjectIdStr = subjectId?.ToString() ?? string.Empty;
        var filter = Builders<User>.Filter.ElemMatch(u => u.ExternalLogins, l => l.Provider == provider && l.SubjectId == subjectIdStr);

        return await _context.FirstOrDefaultAsync(_context.Users, filter, track: track, cancellationToken: cancellationToken);
    }

    public async Task AddAsync(User user, bool track = true, CancellationToken cancellationToken = default)
    {
        await _context.InsertOneAsync(_context.Users, user, track: track, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(User user, bool track = true, CancellationToken cancellationToken = default)
    {
        var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
        await _context.ReplaceAsync(_context.Users, filter, user, track: track, cancellationToken: cancellationToken);
    }


}