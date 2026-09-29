using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tomouh.Auth.Application.Queries.GetUserById;
using Tomouh.Auth.Application.Queries.GetUsers;
using Tomouh.Auth.Contracts.Requests;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Api.Controllers.V1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class UsersController : ApiControllerBase
{
    private readonly ISender _sender;

    public UsersController(CurrentUser? currentUser, ISender sender) : base(currentUser)
    {
        _sender = sender;
    }

    /// <summary>
    /// Returns a paginated list of users exposing only basic public information.
    /// </summary>
    /// <remarks>
    /// **Authorization:** Any authenticated user.
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserPublicResult>, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUsers(
        [FromQuery] GetUsersFiltrationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUsersQuery(request.SearchTerm, request.Email, request.Ids, request.Metadata, request.PageIndex, request.PageSize);
        var result = await _sender.Send(query, cancellationToken: cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Returns a single user with privacy-aware fields, roles and metadata.
    /// </summary>
    /// <remarks>
    /// **Privacy:** Private Permissions and private metadata are included only when the
    /// caller is the account owner or holds the 'User.ReadPrivates' permission. Otherwise
    /// only public metadata and basic data are returned.
    /// </remarks>
    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(ApiResponse<UserDetailedResult, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUserById(
        [FromRoute] Guid userId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUserByIdQuery(userId);
        var result = await _sender.Send(query, cancellationToken);
        return MapResult(result);
    }
}