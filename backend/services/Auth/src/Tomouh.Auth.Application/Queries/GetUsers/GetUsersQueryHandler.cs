using MediatR;
using Tomouh.Auth.Application.Interfaces;
using Tomouh.Auth.Contracts.Responses;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Shared.Kernel.Enums;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Queries.GetUsers;

public class GetUsersQueryHandler(
    IUserRepository _userRepository,
    CurrentUser _currentUser
    ) : IRequestHandler<GetUsersQuery, ResultOf<PagedResult<UserPublicResult>>>
{
    public async Task<ResultOf<PagedResult<UserPublicResult>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            int pageIndex = Math.Max(request.PageIndex, 0);
            int pageSize = Math.Clamp(request.PageSize, 1, 100);

            var pagedUsers = await _userRepository.GetPagedAsync(
                searchTerm: request.SearchTerm,
                email: request.Email,
                metadataFilters: request.MetadataFilters,
                ids: request.Ids,
                pageIndex: pageIndex,
                pageSize: pageSize,
                track: false,
                cancellationToken: cancellationToken
                );

            if (pagedUsers.IsEmpty)
                return Error.NotFound(
                    code: "NoUsersFoundForTheSpecifiedCriteria",
                    description: "No users found matching the specified criteria."
                    );

            bool canViewPrivateData = _currentUser.IsAuthenticated
                && _currentUser.HasPermission(Permissions.User.ReadPrivates);

            var projected = pagedUsers.Items
                .Select(u => ToPublicResult(u, canViewPrivateData))
                .ToList();

            return new PagedResult<UserPublicResult>(projected, pagedUsers.TotalCount);
        }
        catch (Exception ex)
        {
            return Error.Failure(
                code: "GetUsersQueryHandler",
                description: ex.Message
            );
        }
    }

    private static UserPublicResult ToPublicResult(User user, bool canViewPrivateData)
    {
        bool canViewFirstName = canViewPrivateData || user.IsFieldPublic(AccountFields.FirstName);
        bool canViewLastName = canViewPrivateData || user.IsFieldPublic(AccountFields.LastName);

        return new UserPublicResult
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
            Metadata = canViewPrivateData
                ? user.Metadata.ToHashSet()
                : user.Metadata.Where(m => m.IsPublic).ToHashSet()
        };
    }
}
