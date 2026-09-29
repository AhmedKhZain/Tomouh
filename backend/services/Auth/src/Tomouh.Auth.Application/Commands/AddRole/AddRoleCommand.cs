using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Enums;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.AddRole;

[Authorize(roles: RolesNames.SystemOwnerName, permissions: Permissions.User.AddRole, requireAnding: true)]
public record AddRoleCommand(
    Guid TargetUserId,
    string Role,
    Guid RequestId)
    : ICommand<ResultOf<Done>>,
    IIdempotentRequest,
    IEventsIncludedRequest,
    IValidateableRequest;
