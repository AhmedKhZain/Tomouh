using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tomouh.Auth.Api.Filters;
using Tomouh.Auth.Application.Commands.AddExternalLogin;
using Tomouh.Auth.Application.Commands.AddOrUpdateMetadata;
using Tomouh.Auth.Application.Commands.ConfirmEmail;
using Tomouh.Auth.Application.Commands.RemoveExternalLogin;
using Tomouh.Auth.Application.Commands.RemoveMetadata;
using Tomouh.Auth.Application.Commands.SetFieldVisibility;
using Tomouh.Auth.Application.Commands.UpdateUserData;
using Tomouh.Auth.Contracts.Requests;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Api.Controllers.V1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class UserDataController : ApiControllerBase
{
    private readonly IMediator _sender;

    public UserDataController(CurrentUser? currentUser, IMediator sender) : base(currentUser)
    {
        _sender = sender;
    }

    /// <summary>
    /// Links a new external OAuth provider account to the currently authenticated user.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate link attempts.
    /// </remarks>
    [HttpPost("external-logins")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> AddExternalLogin(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromBody] AddExternalLoginRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new AddExternalLoginCommand(
            request.Provider, request.Token, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Unlinks an external OAuth provider account from the currently authenticated user.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Unlinking an already missing provider yields the same result state.
    /// </remarks>
    [HttpDelete("external-logins/{provider}")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> RemoveExternalLogin(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] AuthProvider provider,
        CancellationToken cancellationToken = default
        )
    {
        var command = new RemoveExternalLoginCommand(provider, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Finalizes the registration account path by validating the provided email token challenge sequence sent to the user inbox.
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Submitting the exact same confirmation parameters multiple times safely maps to the same finalized verified outcome.
    /// </remarks>
    [HttpPost("confirm-email")]
    [ProducesResponseType(typeof(ApiResponse<AuthenticationResult, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> ConfirmEmail(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromBody] ConfirmEmailRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new ConfirmEmailCommand(request.Token, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Updates the core basic data of the currently authenticated user (show name, names, email).
    /// </summary>
    /// <remarks>
    /// **Idempotent:** Yes. Requires 'X-Idempotency-Key' header to prevent duplicate update attempts.
    /// </remarks>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> UpdateProfile(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromBody] UpdateUserDataRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new UpdateUserDataCommand(
            request.ShowName, request.FirstName, request.LastName,
            request.Email, idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Marks a single account field as public or private.
    /// </summary>
    /// <remarks>
    /// **Privacy:** Every field can be private, including the show name and the individual
    /// name parts. Private fields are hidden from other users unless they hold the
    /// 'User.ReadPrivates' permission.
    /// </remarks>
    [HttpPut("privacy")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetFieldVisibility(
        [FromBody] SetFieldVisibilityRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new SetFieldVisibilityCommand(request.Field, request.IsPublic);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Adds or updates a metadata key-value pair on the currently authenticated user.
    /// </summary>
    [HttpPut("metadata")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddOrUpdateMetadata(
        [FromBody] AddOrUpdateMetadataRequest request,
        CancellationToken cancellationToken = default
        )
    {
        var command = new AddOrUpdateMetadataCommand(
            request.Key, request.Value, request.IsPublic, request.MetadataType);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }

    /// <summary>
    /// Removes a metadata key from the currently authenticated user.
    /// </summary>
    [HttpDelete("metadata/{key}")]
    [ProducesResponseType(typeof(ApiResponse<Done, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object?, object?>), StatusCodes.Status500InternalServerError)]
    [RequireIdempotencyHeader]
    public async Task<IActionResult> RemoveMetadata(
        [FromHeader(Name = "X-Idempotency-Key")] Guid idempotencyKey,
        [FromRoute] string key,
        CancellationToken cancellationToken = default
        )
    {
        var command = new RemoveMetadataCommand(key);
        var result = await _sender.Send(command, cancellationToken);
        return MapResult(result);
    }
}
