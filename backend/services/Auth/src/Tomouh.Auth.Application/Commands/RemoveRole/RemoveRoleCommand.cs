using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Enums;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.RemoveRole;

[Authorize(roles: RolesNames.SystemOwnerName, permissions: Permissions.User.RemoveRole, requireAnding: true)]
public record RemoveRoleCommand(
    Guid TargetUserId,
    string Role,
    Guid RequestId)
    : ICommand<ResultOf<Done>>,
    IIdempotentRequest,
    IEventsIncludedRequest,
    IValidateableRequest;
