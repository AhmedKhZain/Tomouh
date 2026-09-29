using System.Linq.Expressions;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, bool track = true, CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(string email, bool track = true, CancellationToken cancellationToken = default);

    Task<User?> GetByProviderSubjectIdAsync(string provider, object subjectId, bool track = true, CancellationToken cancellationToken = default);

    Task AddAsync(User user, bool track = true, CancellationToken cancellationToken = default);

    Task UpdateAsync(User user, bool track = true, CancellationToken cancellationToken = default);


    Task<PagedResult<User>> GetPagedAsync(
            string? searchTerm = null,
            string? email = null,
            Dictionary<string, string>? metadataFilters = null,
            IEnumerable<Guid>? ids = null,
            DateTime? joinedAfter = null,
            DateTime? joinedBefore = null,
            int pageIndex = 0,
            int pageSize = 12,
            bool track = true,
            CancellationToken cancellationToken = default);

    Task<PagedResult<UserPublicResult>> GetPagedUsersPublicResultAsync(
        string? searchTerm = null,
        string? email = null,
        Dictionary<string, string>? metadataFilters = null,
        IEnumerable<Guid>? ids = null,
        DateTime? joinedAfter = null,
        DateTime? joinedBefore = null,
        bool canReadPrivateMetadata = false,
        int pageIndex = 0,
        int pageSize = 12,
        CancellationToken cancellationToken = default);

    Task<List<User>> GetListAsync(
            string? searchTerm = null,
            string? email = null,
            Dictionary<string, string>? metadataFilters = null,
            IEnumerable<Guid>? ids = null,
            DateTime? joinedAfter = null,
            DateTime? joinedBefore = null,
            int pageIndex = 0,
            int pageSize = 12,
            bool track = true,
            CancellationToken cancellationToken = default);


    Task<List<TModel>> GetProjectedListAsync<TModel>(
            Expression<Func<User, TModel>> selector,
            string? searchTerm = null,
            string? email = null,
            Dictionary<string, string>? metadataFilters = null,
            IEnumerable<Guid>? ids = null,
            DateTime? joinedAfter = null,
            DateTime? joinedBefore = null,
            int pageIndex = 0,
            int pageSize = 12,
            CancellationToken cancellationToken = default);
    Task<PagedResult<TModel>> GetProjectedPagedListAsync<TModel>(
            Expression<Func<User, TModel>> selector,
            string? searchTerm = null,
            string? email = null,
            Dictionary<string, string>? metadataFilters = null,
            IEnumerable<Guid>? ids = null,
            DateTime? joinedAfter = null,
            DateTime? joinedBefore = null,
            int pageIndex = 0,
            int pageSize = 12,
            CancellationToken cancellationToken = default);
}