using Tomouh.Auth.Domain.ValueObjects;
using Tomouh.Shared.Kernel.DataAnnotation;
using Tomouh.Shared.Kernel.Requests;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Application.Commands.AddOrUpdateMetadata;

[Authorize]
public record AddOrUpdateMetadataCommand(
    string Key,
    string Value,
    bool IsPublic,
    AccountMetadataType MetadataType)
    : ICommand<ResultOf<Done>>,
    IEventsIncludedRequest,
    IValidateableRequest;
