using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Api.Controllers.V1;

[ApiVersion("1.0")]
[Route("api/auth")]
[ApiController]
[AllowAnonymous]
public class KeysController : ControllerBase
{
    private readonly IJwtKeyProvider _keyProvider;

    public KeysController(IJwtKeyProvider keyProvider)
    {
        _keyProvider = keyProvider;
    }

    /// <summary>
    /// Returns the currently active JWT signing key identifier (kid) and its public key in PEM format.
    /// This endpoint is used by other microservices and bootstrap processes to validate issued tokens.
    /// </summary>
    [HttpGet("public-key")]
    public async Task<IActionResult> GetActivePublicKey(CancellationToken cancellationToken = default)
    {
        var activeKey = await _keyProvider.GetActiveKeyAsync(cancellationToken);
        if (activeKey is null)
        {
            return NotFound(new { message = "No active JWT signing key is currently available." });
        }

        return Ok(new PublicKeyDescriptor(activeKey.KeyId, activeKey.PublicKeyPem));
    }
}