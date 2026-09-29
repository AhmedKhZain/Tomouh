using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.RemoveMetadata;

[Authorize]
public record RemoveMetadataCommand(string Key)
    : ICommand<ResultOf<Done>>,
    IEventsIncludedRequest,
    IValidateableRequest;
