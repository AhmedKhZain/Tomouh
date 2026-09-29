using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Api.Controllers.V1;

/// <summary>
/// Publishes the public half of the JWT signing keys. Consuming services use these endpoints as
/// the fallback of their local key store when they receive a token signed with an unknown key.
/// </summary>
[ApiVersion("1.0")]
[Route("api/auth")]
[ApiController]
[AllowAnonymous]
public class KeysController : ControllerBase
{
    private readonly IJwtPublicKeyProvider _keyProvider;

    public KeysController(IJwtPublicKeyProvider keyProvider)
    {
        _keyProvider = keyProvider;
    }

    /// <summary>
    /// Returns the key identifier (kid) of the active signing key together with its public key in
    /// PEM format.
    /// </summary>
    [HttpGet("public-key")]
    [ProducesResponseType(typeof(PublicKeyDescriptor), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActivePublicKey(CancellationToken cancellationToken = default)
    {
        var activeKey = await _keyProvider.GetActivePublicKeyAsync(cancellationToken);
        if (activeKey is null)
        {
            return NotFound(new { message = "No active JWT signing key is currently available." });
        }

        return Ok(ToDescriptor(activeKey.KeyId, activeKey.PublicKeyPem));
    }

    /// <summary>
    /// Returns every key that may still validate a signature, which is what a JWKS style consumer
    /// needs right after a rotation.
    /// </summary>
    [HttpGet("keys")]
    [ProducesResponseType(typeof(IReadOnlyList<PublicKeyDescriptor>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsableKeys(CancellationToken cancellationToken = default)
    {
        var keys = await _keyProvider.GetUsablePublicKeysAsync(cancellationToken);

        var descriptors = keys
            .Select(key => ToDescriptor(key.KeyId, key.PublicKeyPem))
            .ToList();

        return Ok(descriptors);
    }

    /// <summary>
    /// Returns the public key registered under a specific key identifier (kid).
    /// </summary>
    /// <param name="keyId">The key identifier taken from the JWT header.</param>
    [HttpGet("keys/{keyId}")]
    [ProducesResponseType(typeof(PublicKeyDescriptor), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetKeyByKeyId(string keyId, CancellationToken cancellationToken = default)
    {
        var key = await _keyProvider.GetPublicKeyAsync(keyId, cancellationToken);
        if (key is null)
        {
            return NotFound(new { message = $"No JWT signing key is registered for '{keyId}'." });
        }

        return Ok(ToDescriptor(key.KeyId, key.PublicKeyPem));
    }

    private static PublicKeyDescriptor ToDescriptor(string keyId, string publicKeyPem)
        => new(keyId, publicKeyPem);
}
