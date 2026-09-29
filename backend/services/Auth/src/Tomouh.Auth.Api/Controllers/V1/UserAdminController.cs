using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tomouh.Auth.Api.Filters;
using Tomouh.Auth.Application.Commands.AddRole;
using Tomouh.Auth.Application.Commands.GrantPermission;
using Tomouh.Auth.Application.Commands.RemoveRole;
using Tomouh.Auth.Application.Commands.RevokePermission;
using Tomouh.Auth.Application.Commands.SetAccountActivationStatus;
using Tomouh.Auth.Application.Commands.SetBlockStatus;
using Tomouh.Auth.Application.Commands.SetCommentingStatus;
using Tomouh.Auth.Contracts.Requests;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Api.Controllers.V1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class UserAdminController : ApiControllerBase
{
    private readonly ISender _sender;

    public UserAdminController(CurrentUser? currentUser, ISender sender) : base(currentUser)
    {
        _sender = sender;
    }

    /// <summary>
    /// Activates or deactivates the target user account.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate status updates.
    /// **Authorization:** Requires the 'User.Status.SetActivation' permission.
    /// </remarks>
    [HttpPut("{userId}/activation-status")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> SetAccountActivationStatus(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromBody] SetAccountActivationStatusRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new SetAccountActivationStatusCommand(
            userId, request.IsActive, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Enables or disables the target user's ability to post comments.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate status updates.
    /// **Authorization:** Requires the 'User.Status.SetCommenting' permission.
    /// </remarks>
    [HttpPut("{userId}/commenting-status")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> SetCommentingStatus(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromBody] SetCommentingStatusRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new SetCommentingStatusCommand(
            userId, request.IsDisabled, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Blocks or unblocks the target user account, managing its activation state as well.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate block operations.
    /// **Authorization:** Requires the 'User.Status.SetBlock' permission.
    /// </remarks>
    [HttpPut("{userId}/block-status")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> SetBlockStatus(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromBody] SetBlockStatusRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new SetBlockStatusCommand(
            userId, request.IsBlocked, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Adds a role to the target user account.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate role additions.
    /// **Authorization:** Requires the 'SystemOwner' role AND the 'User.Update' permission.
    /// </remarks>
    [HttpPost("{userId}/roles")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> AddRole(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromBody] AddRoleRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new AddRoleCommand(userId, request.Role, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Removes a role from the target user account.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate role removals.
    /// **Authorization:** Requires the 'SystemOwner' role AND the 'User.Update' permission.
    /// </remarks>
    [HttpDelete("{userId}/roles/{role}")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> RemoveRole(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromRoute] string role,
        CancellationToken cancellationToken = default
        )
    {
        var command = new RemoveRoleCommand(userId, role, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Grants a specific permission directly to the target user account.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate grant attempts.
    /// **Authorization:** Requires the 'SystemOwner' role AND the 'User.Permission.Add' permission.
    /// </remarks>
    [HttpPost("{userId}/permissions")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> GrantPermission(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromBody] GrantPermissionRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new GrantPermissionCommand(
            userId, request.Permission, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Revokes a specific permission from the target user account.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate revoke attempts.
    /// **Authorization:** Requires the 'SystemOwner' role AND the 'User.Permission.Delete' permission.
    /// </remarks>
    [HttpDelete("{userId}/permissions/{permission}")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> RevokePermission(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] Guid userId,
        [FromRoute] string permission,
        CancellationToken cancellationToken = default
        )
    {
        var command = new RevokePermissionCommand(userId, permission, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }
}
