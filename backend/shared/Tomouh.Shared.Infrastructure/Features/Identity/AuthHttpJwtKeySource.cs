using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Features.Identity;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Shared.Infrastructure.Features.Identity;

/// <summary>
/// Fetches public signing keys from the Auth service HTTP API. This is the last level of the
/// consumer hierarchy: it is only reached when the key is neither in the process memory nor in
/// Redis, which keeps the Auth service off the hot validation path.
/// </summary>
public sealed class AuthHttpJwtKeySource : IJwtKeyRemoteSource
{
    private readonly HttpClient _httpClient;
    private readonly AuthServiceOptions _authServiceOptions;
    private readonly ILogger<AuthHttpJwtKeySource> _logger;

    public AuthHttpJwtKeySource(
        HttpClient httpClient,
        IOptions<AuthServiceOptions> authServiceOptions,
        ILogger<AuthHttpJwtKeySource> logger)
    {
        _httpClient = httpClient;
        _authServiceOptions = authServiceOptions.Value;
        _logger = logger;
    }

    public async Task<string?> FetchPublicKeyPemAsync(string keyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyId))
        {
            return null;
        }

        var baseUrl = _authServiceOptions.BaseUrl?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            _logger.LogWarning(
                "No '{SectionName}:{SettingName}' is configured, so the public key of '{KeyId}' cannot be fetched from Auth.",
                AuthServiceOptions.SectionName,
                nameof(AuthServiceOptions.BaseUrl),
                keyId);

            return null;
        }

        var requestUri = $"{baseUrl}/api/auth/keys/{Uri.EscapeDataString(keyId)}";

        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            _logger.LogWarning("The Auth service does not know a JWT signing key with id '{KeyId}'.", keyId);
            return null;
        }

        response.EnsureSuccessStatusCode();

        var descriptor = await response.Content.ReadFromJsonAsync<PublicKeyDescriptor>(cancellationToken: cancellationToken);

        _logger.LogInformation("Fetched the JWT public key '{KeyId}' from the Auth service.", keyId);

        return descriptor?.PublicKeyPem;
    }
}
