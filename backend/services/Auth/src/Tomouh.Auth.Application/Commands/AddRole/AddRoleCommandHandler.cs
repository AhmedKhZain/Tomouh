using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Domain;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.AddRole;

public class AddRoleCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<AddRoleCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(AddRoleCommand request, CancellationToken cancellationToken)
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

            var addRoleResult = user.AddRole(role, _currentUser.Id!.Value);
            if (addRoleResult.IsFailure)
            {
                return addRoleResult.Error!;
            }

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Created;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "AddRoleCommandHandler",
                description: ex.Message
            );
        }
    }
}
