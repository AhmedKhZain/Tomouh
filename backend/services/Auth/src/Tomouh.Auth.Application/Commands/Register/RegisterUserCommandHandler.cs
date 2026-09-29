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

namespace Tomouh.Auth.Application.Commands.Register;

public class RegisterUserCommandHandler(
    IUserRepository _userRepository,
    IUserTokenRepository _tokenRepository,
    IPasswordHasher _passwordHasher,
    IJwtGenerator _tokenGenerator,
    ITokenHasher _tokenHasher,
    IHttpContextAccessor _httpContextAccessor,
    IOptions<AuthenticationOptions> authenticationOptions)
    : IRequestHandler<RegisterUserCommand, ResultOf<AuthenticationResult>>
{
    private readonly AuthenticationOptions _authenticationOptions = authenticationOptions.Value;

    public async Task<ResultOf<AuthenticationResult>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var exists = await _userRepository.GetByEmailAsync(request.Email, cancellationToken: cancellationToken);
            if (exists != null)
            {
                return Error.DetailedConflict(
                    new AuthenticationResult(exists, "User Exists with the same Email try login."),
                    "RegisterUserCommandHandler.CantRegesterAlreadyRegsterd",
                    "The Email is already registered go back to login");
            }

            var userToAdd = User.CreateLocal(request.ShowName, request.FirstName, request.LastName, request.Email, request.Password, _passwordHasher);

            if (userToAdd.IsFailure)
                return userToAdd.Error!;

            var user = userToAdd.Value;
            await _userRepository.AddAsync(user, cancellationToken: cancellationToken);

            var emailConfirmationResult = user.GenerateToken(
                tokenType: TokenType.EmailConfirmation,
                hasher: _tokenHasher,
                out _);

            if (emailConfirmationResult.IsFailure)
                return emailConfirmationResult.Error!;

            await _tokenRepository.AddAsync(emailConfirmationResult.Value, cancellationToken: cancellationToken);

            var accessToken = await _tokenGenerator.GenerateUserJwt(user, cancellationToken: cancellationToken);

            var refreshTokenResult = user.GenerateToken(TokenType.RefreshToken, _tokenHasher, out var refreshToken);

            if (refreshTokenResult.IsFailure)
                return refreshTokenResult.Error!;

            var tokenEntity = refreshTokenResult.Value;
            await _tokenRepository.AddAsync(tokenEntity, cancellationToken: cancellationToken);



            var refreshTokenCookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.Add(_authenticationOptions.RefreshTokenExpiration),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(_authenticationOptions.RefreshTokenCookieName, refreshToken, refreshTokenCookieOptions);


            return ((AuthenticationResult)
                new FullAuthenticationResult(user, accessToken, DateTime.UtcNow.AddMinutes(30), refreshToken, DateTime.UtcNow.AddTicks(TokenType.RefreshTokenExpiration.Ticks))).AsDone();
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "RegisterUserCommandHandler",
                description: ex.Message
            );
        }
    }
}