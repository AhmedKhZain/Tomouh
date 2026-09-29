using Tomouh.Auth.Contracts.Responses;
using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Queries.GetUserById;

/// <summary>
/// Retrieves a single user with privacy-aware fields, roles and metadata.
/// The response is reduced to public data unless the caller owns the account
/// or holds the User.ReadPrivates permission.
/// </summary>
[Authorize]
public record GetUserByIdQuery(Guid UserId)
    : IQuery<ResultOf<UserDetailedResult>>;