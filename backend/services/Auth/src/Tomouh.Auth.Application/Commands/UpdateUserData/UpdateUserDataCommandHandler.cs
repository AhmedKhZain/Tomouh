using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Auth.Domain.Interfaces;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.UpdateUserData;

public class UpdateUserDataCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository,
    IUserTokenRepository _tokenRepository,
    ITokenHasher _tokenHasher)
        : IRequestHandler<UpdateUserDataCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(UpdateUserDataCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(_currentUser.Id.Value, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            var emailChanged = request.Email is not null &&
                !request.Email.Equals(user.MainEmail.Email, StringComparison.OrdinalIgnoreCase);

            user.UpdateUserData(
                showName: request.ShowName,
                firstName: request.FirstName,
                lastName: request.LastName,
                email: request.Email);

            if (emailChanged)
            {
                var previousTokens = await _tokenRepository.GetListAsync(
                    userId: user.Id,
                    tokenType: TokenType.EmailConfirmation,
                    isUsed: false,
                    isRevoked: false,
                    cancellationToken: cancellationToken);

                foreach (var previousToken in previousTokens)
                {
                    previousToken.Revoke(TokenRevokeCause.Replaced);
                    await _tokenRepository.UpdateAsync(previousToken, cancellationToken: cancellationToken);
                }

                var confirmationTokenResult = user.GenerateToken(
                    tokenType: TokenType.EmailConfirmation,
                    hasher: _tokenHasher,
                    out _);

                if (confirmationTokenResult.IsFailure)
                    return confirmationTokenResult.Error!;

                await _tokenRepository.AddAsync(confirmationTokenResult.Value, cancellationToken: cancellationToken);
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "UpdateUserDataCommandHandler",
                description: ex.Message
            );
        }
    }
}
