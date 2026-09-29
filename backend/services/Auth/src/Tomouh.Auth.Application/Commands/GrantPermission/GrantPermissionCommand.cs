using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Enums;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.GrantPermission;

[Authorize(roles: RolesNames.SystemOwnerName, permissions: Permissions.User.AddPermission, requireAnding: true)]
public record GrantPermissionCommand(
    Guid TargetUserId,
    string Permission,
    Guid RequestId)
    : ICommand<ResultOf<Done>>,
    IIdempotentRequest,
    IEventsIncludedRequest,
    IValidateableRequest;
