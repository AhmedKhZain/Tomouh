using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Auth.Domain.Interfaces;
using Tomouh.Shared.Kernel.Extensions;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Queries.RefreshToken;

public class RefreshTokenQueryHandler(
    IUserRepository _userRepository,
    IUserTokenRepository _tokenRepository,
    IJwtGenerator _tokenGenerator,
    ITokenHasher _tokenHasher,
    IHttpContextAccessor _httpContextAccessor,
    IOptions<AuthenticationOptions> authenticationOptions)
        : IRequestHandler<RefreshTokenQuery, ResultOf<AuthenticationResult>>
{
    private readonly AuthenticationOptions _authenticationOptions = authenticationOptions.Value;

    public async Task<ResultOf<AuthenticationResult>> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var cookieToken = _httpContextAccessor.HttpContext?.Request.Cookies[_authenticationOptions.RefreshTokenCookieName];
            var token = !string.IsNullOrEmpty(cookieToken) ? cookieToken : request.Token;

            if (string.IsNullOrEmpty(token))
                return AuthenticationErrors.RefreshTokenMissing;

            var hashResult = _tokenHasher.Hash(token);
            if (hashResult.IsFailure)
                return hashResult.Error!;

            // Do not filter out used/revoked tokens here: a replayed refresh token must be
            // detected so the whole token family can be revoked.
            var tokenEntity = await _tokenRepository.GetAsync(
                tokenHash: hashResult.Value,
                tokenType: TokenType.RefreshToken,
                includeExpired: true,
                cancellationToken: cancellationToken);

            if (tokenEntity is null)
                return AuthenticationErrors.InvalidRefreshToken;

            if (tokenEntity.IsUsed || tokenEntity.IsRevoked)
            {
                await RevokeRefreshTokenFamilyAsync(tokenEntity, cancellationToken);
                return AuthenticationErrors.RefreshTokenReuseDetected;
            }

            if (tokenEntity.IsExpired)
                return AuthenticationErrors.InvalidRefreshToken;

            // Verify and consume the exact token supplied by the caller (cookie or body).
            var tokenUseResult = tokenEntity.MarkUsed(token, _tokenHasher);
            if (tokenUseResult.IsFailure)
                return tokenUseResult.Error!;

            tokenEntity.Revoke(TokenRevokeCause.Used);

            var user = await _userRepository.GetByIdAsync(tokenEntity.UserId, cancellationToken: cancellationToken);
            if (user is null)
                return AuthenticationErrors.UserNotFound;

            await _tokenRepository.UpdateAsync(tokenEntity, cancellationToken: cancellationToken);

            var newAccessToken = await _tokenGenerator.GenerateUserJwt(user, cancellationToken: cancellationToken);

            var newRefreshTokenResult = user.GenerateToken(TokenType.RefreshToken, _tokenHasher, out var newRefreshToken);
            if (newRefreshTokenResult.IsFailure)
                return newRefreshTokenResult.Error!;

            var newTokenEntity = newRefreshTokenResult.Value;
            await _tokenRepository.AddAsync(newTokenEntity, cancellationToken);

            var refreshTokenCookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.Add(_authenticationOptions.RefreshTokenExpiration),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(_authenticationOptions.RefreshTokenCookieName, newRefreshToken, refreshTokenCookieOptions);

            return ((AuthenticationResult)
                new FullAuthenticationResult(user, newAccessToken, DateTime.UtcNow.AddMinutes(30), newRefreshToken, DateTime.UtcNow.AddTicks(TokenType.RefreshTokenExpiration.Ticks))).AsDone();
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "RefreshTokenQueryHandler",
                description: ex.Message
            );
        }
    }

    private async Task RevokeRefreshTokenFamilyAsync(UserToken presentedToken, CancellationToken cancellationToken)
    {
        if (!presentedToken.IsRevoked)
        {
            presentedToken.Revoke(TokenRevokeCause.ReuseDetected);
            await _tokenRepository.UpdateAsync(presentedToken, cancellationToken);
        }

        var activeTokens = await _tokenRepository.GetListAsync(
            userId: presentedToken.UserId,
            tokenType: TokenType.RefreshToken,
            isUsed: false,
            isRevoked: false,
            cancellationToken: cancellationToken);

        foreach (var activeToken in activeTokens)
        {
            activeToken.Revoke(TokenRevokeCause.ReuseDetected);
            await _tokenRepository.UpdateAsync(activeToken, cancellationToken);
        }
    }
}
