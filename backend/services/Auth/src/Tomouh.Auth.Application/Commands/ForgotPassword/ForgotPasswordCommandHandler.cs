using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Auth.Domain.Interfaces;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler(
    IUserRepository _userRepository,
    IUserTokenRepository _tokenRepository,
    ITokenHasher _tokenHasher)
        : IRequestHandler<ForgotPasswordCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken: cancellationToken);
            if (user == null)
            {
                return Done.Default;
            }
            var tokenCreationResult = user.GenerateToken(
                tokenType: TokenType.PasswordReset,
                hasher: _tokenHasher,
                out var token);
            if (tokenCreationResult.IsFailure)
                return tokenCreationResult.Error!;

            await _tokenRepository.AddAsync(tokenCreationResult.Value, cancellationToken: cancellationToken);

            return Done.Default;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "ForgotPasswordCommandHandler",
                description: ex.Message
            );
        }
    }
}
