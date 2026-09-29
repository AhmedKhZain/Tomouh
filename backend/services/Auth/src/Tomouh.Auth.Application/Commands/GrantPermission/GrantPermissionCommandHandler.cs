using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.GrantPermission;

public class GrantPermissionCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<GrantPermissionCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(GrantPermissionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(request.TargetUserId, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            var grantResult = user.GrantPermission(request.Permission, _currentUser.Id!.Value);
            if (grantResult.IsFailure)
            {
                return grantResult.Error!;
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "GrantPermissionCommandHandler",
                description: ex.Message
            );
        }
    }
}
