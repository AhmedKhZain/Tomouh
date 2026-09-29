using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Commands.AddOrUpdateMetadata;

public class AddOrUpdateMetadataCommandHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository)
        : IRequestHandler<AddOrUpdateMetadataCommand, ResultOf<Done>>
{
    public async Task<ResultOf<Done>> Handle(AddOrUpdateMetadataCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(_currentUser.Id.Value, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            user.AddOrUpdateMetadata(request.Key, request.Value, request.MetadataType, request.IsPublic);

            await _userRepository.UpdateAsync(user, cancellationToken: cancellationToken);

            return Done.Updated;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "AddOrUpdateMetadataCommandHandler",
                description: ex.Message
            );
        }
    }
}
