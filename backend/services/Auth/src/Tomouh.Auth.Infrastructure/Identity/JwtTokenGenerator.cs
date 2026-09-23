using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Shared.Infrastructure.OptionsModels;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Auth.Infrastructure.Identity;

public class JwtGenerator : IJwtGenerator
{
    private readonly JwtOptions _jwtOptions;
    private readonly IJwtKeyProvider _keyProvider;

    public JwtGenerator(IOptions<JwtOptions> jwtOptions, IJwtKeyProvider keyProvider)
    {
        _jwtOptions = jwtOptions.Value;
        _keyProvider = keyProvider;
    }

    public async Task<string> GenerateUserJwt(User user, CancellationToken cancellationToken = default)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(CustomClaimTypes.UserId, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(CustomClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.MainEmail.Email),
            new(CustomClaimTypes.Email, user.MainEmail.Email)
        };

        var roles = user.Profiles.Select(p => p.Role.Name).Distinct();
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var permissions = user.Profiles.SelectMany(p => p.Permissions).Distinct();
        foreach (var permission in permissions)
        {
            claims.Add(new Claim(CustomClaimTypes.Permission, permission));
        }

        var activeKey = await _keyProvider.GetActiveKeyAsync(cancellationToken)
            ?? throw new InvalidOperationException("No active JWT signing key is available for token generation.");

        using var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(activeKey.PrivateKeyPem.ToCharArray());

        var key = new ECDsaSecurityKey(ecdsa);
        var credentials = new SigningCredentials(key, SecurityAlgorithms.EcdsaSha256);
        var header = new JwtHeader(credentials);
        header["kid"] = activeKey.KeyId;

        var payload = new JwtPayload(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.TokenExpirationInMinutes)
        );

        var token = new JwtSecurityToken(header, payload);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}