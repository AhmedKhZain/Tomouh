using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.SetFieldVisibility;

[Authorize]
public record SetFieldVisibilityCommand(
    string Field,
    bool IsPublic)
    : ICommand<ResultOf<Done>>,
    IEventsIncludedRequest,
    IValidateableRequest;
