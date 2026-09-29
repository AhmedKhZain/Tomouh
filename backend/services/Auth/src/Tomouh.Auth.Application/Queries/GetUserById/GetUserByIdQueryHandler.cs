using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Shared.Kernel.Enums;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;
using static Tomouh.Auth.Application.Common.AuthenticationCommon;

namespace Tomouh.Auth.Application.Queries.GetUserById;

public class GetUserByIdQueryHandler(
    CurrentUser _currentUser,
    IUserRepository _userRepository
    ) : IRequestHandler<GetUserByIdQuery, ResultOf<UserDetailedResult>>
{
    public async Task<ResultOf<UserDetailedResult>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken: cancellationToken);
            if (user is null)
            {
                return AuthenticationErrors.UserNotFound;
            }

            bool canViewPrivateData = _currentUser.IsAuthenticated
                && (_currentUser.Id == request.UserId
                    || _currentUser.HasPermission(Permissions.User.ReadPrivates));

            bool canViewFirstName = canViewPrivateData || user.IsFieldPublic(AccountFields.FirstName);
            bool canViewLastName = canViewPrivateData || user.IsFieldPublic(AccountFields.LastName);

            return new UserDetailedResult
            {
                Id = user.Id,
                ShowName = canViewPrivateData || user.IsFieldPublic(AccountFields.ShowName)
                    ? user.ShowName
                    : null,
                FullName = canViewFirstName && canViewLastName
                    ? user.FullName
                    : null,
                Email = canViewPrivateData || user.IsFieldPublic(AccountFields.Email)
                    ? user.MainEmail.Email
                    : null,
                ProfilePhotoPath = canViewPrivateData || user.IsFieldPublic(AccountFields.ProfilePhotoPath)
                    ? user.ProfilePhotoPath
                    : null,
                IsActive = user.Status.IsActive,
                IsBlocked = user.Status.IsBlocked,
                IsCommentingDisabled = user.Status.IsCommentingDisabled,
                CreatedAt = user.CreatedAt,
                Roles = user.Roles.Select(r => r.Name).ToList(),
                Permissions = canViewPrivateData ? user.Permissions.ToList() : null,
                Metadata = canViewPrivateData
                    ? user.Metadata.ToList()
                    : user.Metadata.Where(m => m.IsPublic).ToList()
            };
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "GetUserByIdQueryHandler",
                description: ex.Message
            );
        }
    }
}
