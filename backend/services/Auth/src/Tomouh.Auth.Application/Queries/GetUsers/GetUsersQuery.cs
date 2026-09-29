using Tomouh.Auth.Contracts.Responses;
using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Queries.GetUsers;

/// <summary>
/// Retrieves a paginated list of users exposing only basic public information.
/// </summary>
[Authorize]
public record GetUsersQuery(
    string? SearchTerm = null,
    string? Email = null,
    List<Guid>? Ids = null,
    Dictionary<string, string>? MetadataFilters = null,
    int PageIndex = 0,
    int PageSize = 12)
    : IQuery<ResultOf<PagedResult<UserPublicResult>>>;