using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.RemoveRole;

public class RemoveRoleCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<RemoveRoleCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var role = Role.FromName(request.Role);
            if (role is null)
            {
                return UserErrors.InvalidRole;
            }

            var user = await _userRepository.GetByIdAsync(request.TargetUserId, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            var removeRoleResult = user.RemoveRole(role, _currentUser.Id!.Value);
            if (removeRoleResult.IsFailure)
            {
                return removeRoleResult.Error!;
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "RemoveRoleCommandHandler",
                description: ex.Message
            );
        }
    }
}
