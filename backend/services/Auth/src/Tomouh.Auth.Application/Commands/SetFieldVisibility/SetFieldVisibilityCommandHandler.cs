using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.SetFieldVisibility;

public class SetFieldVisibilityCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<SetFieldVisibilityCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(SetFieldVisibilityCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(_currentUser.Id.Value, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            var visibilityResult = user.SetFieldVisibility(
                request.Field, request.IsPublic, _currentUser.Id.Value);

            if (visibilityResult.IsFailure)
            {
                return visibilityResult.Error!;
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "SetFieldVisibilityCommandHandler",
                description: ex.Message
            );
        }
    }
}
