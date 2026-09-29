using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.RemoveMetadata;

public class RemoveMetadataCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<RemoveMetadataCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(RemoveMetadataCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(_currentUser.Id.Value, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            var removeResult = user.RemoveMetadata(request.Key);
            if (removeResult.IsFailure)
            {
                return removeResult.Error!;
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "RemoveMetadataCommandHandler",
                description: ex.Message
            );
        }
    }
}
