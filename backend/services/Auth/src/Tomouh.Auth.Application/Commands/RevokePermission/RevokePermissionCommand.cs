using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Enums;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.RevokePermission;

[Authorize(roles: RolesNames.SystemOwnerName, permissions: Permissions.User.DeletePermission, requireAnding: true)]
public record RevokePermissionCommand(
    Guid TargetUserId,
    string Permission,
    Guid RequestId)
    : ICommand<ResultOf<Done>>,
    IIdempotentRequest,
    IEventsIncludedRequest,
    IValidateableRequest;
