using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.RevokePermission;

public class RevokePermissionCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<RevokePermissionCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(RevokePermissionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(request.TargetUserId, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            var revokeResult = user.RevokePermission(request.Permission, _currentUser.Id!.Value);
            if (revokeResult.IsFailure)
            {
                return revokeResult.Error!;
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "RevokePermissionCommandHandler",
                description: ex.Message
            );
        }
    }
}
