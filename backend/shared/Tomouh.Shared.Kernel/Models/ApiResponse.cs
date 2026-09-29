using Tomouh.Shared.Kernel.Markups;

namespace Tomouh.Shared.Kernel.Models;


public sealed record ApiResponse<TSuccess, TError>(
    bool IsSuccess,
    TSuccess? Data = default,
    ApiErrorResponse? Error = default,
    ApiErrorDetailedResponse<TError>? DetailedError = default,
    string? Message = null,
    int StatusCode = 200,
    DateTime ArriveAt = default,
    DateTime ResponseTime = default,
    string? ValueType = null,
    int? Count = null,
    long? TotalCount = null,
    Guid? UserId = null,
    string? IpAddress = null,
    double? DurationOfServiceInMilliseconds = null
);

public record ApiErrorResponse(
    string Code,
    string Description
);
// it's nolonger imherting this ApiErrorResponse(Code, Description)

public record ApiErrorDetailedResponse<T>(
    string Code,
    string Description,
    T? Metadata = default
) : IHasMetadata<T?>;