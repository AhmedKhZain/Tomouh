using Microsoft.AspNetCore.Mvc;
using System.Collections;
using Tomouh.Shared.Kernel.Markups;
using Tomouh.Shared.Kernel.Models;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Api.Controllers.V1;

public class ApiControllerBase : ControllerBase
{
    protected readonly CurrentUser? _currentUser;
    private readonly DateTime _requestArrive;

    public ApiControllerBase(CurrentUser? currentUser)
    {
        _currentUser = currentUser;
        _requestArrive = DateTime.UtcNow;
    }

    protected IActionResult Success<T>(T value, DoneStatus status)
    {
        return status switch
        {
            DoneStatus.Created
                => StatusCode(201, CreateSuccessResponse(value, "Created successfully", 201)),

            DoneStatus.Done
                => Ok(CreateSuccessResponse(value, "Success", 200)),

            DoneStatus.Accepted
                => Accepted(CreateSuccessResponse(value, "Accepted", 202)),

            DoneStatus.PartialZeroCount
                => StatusCode(206, CreateSuccessResponse(value, "Zero object found", 206, 0, null)),

            DoneStatus.Partial when value is IEnumerable<ITotalCountIncluded> countIncludeds
                => StatusCode(206, CreateSuccessResponse(value, "Partial content", 206, countIncludeds.Count(), countIncludeds.FirstOrDefault()?.TotalCount)),

            DoneStatus.Partial when value is ITotalCountIncluded countIncluded
                => StatusCode(206, CreateSuccessResponse(value, "Partial content", 206, 1, countIncluded.TotalCount)),

            DoneStatus.Partial when value is IEnumerable enumerable
                => StatusCode(206, CreateSuccessResponse(value, "Partial content", 206, enumerable.Cast<object>().Count())),
            DoneStatus.Partial
                => StatusCode(206, CreateSuccessResponse(value, "Partial content", 206)),

            DoneStatus.NoContent
                => StatusCode(204),

            _ => Ok(CreateSuccessResponse(value, "Success", 200))
        };
    }

    protected IActionResult ErrorsPassed(Error? error)
    {
        error ??= Error.Unexpected("Unexpected.Error", "An unexpected error occurred.");

        var statusCode = error.Type switch
        {
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status403Forbidden,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError,
        };

        return StatusCode(statusCode, CreateErrorResponse(error, statusCode));
    }

    // دالة موحدة لبناء الـ Success Response
    private ApiResponse<T, object?> CreateSuccessResponse<T>(
        T? data,
        string? message,
        int statusCode,
        int? count = null,
        long? totalCount = null)
    {
        var responseTime = DateTime.UtcNow;
        var duration = responseTime - _requestArrive;
        return new ApiResponse<T, object?>(
            IsSuccess: true,
            Data: data,
            Message: message,
            StatusCode: statusCode,
            ResponseTime: responseTime,
            ArriveAt: _requestArrive,
            ValueType: typeof(T).Name,
            Count: count,
            TotalCount: totalCount,
            UserId: _currentUser?.Id,
            IpAddress: _currentUser?.UserIP?.ToString(),
            DurationOfServiceInMilliseconds: duration.TotalMilliseconds
        );
    }

    private ApiResponse<object?, object?> CreateErrorResponse(Error error, int statusCode)
    {
        var responseTime = DateTime.UtcNow;
        var duration = responseTime - _requestArrive;

        var metadata = error is IHasMetadata hasMetadata ? hasMetadata.MetadataObject : null;
        return new ApiResponse<object?, object?>(
            IsSuccess: false,
            Data: null,
            DetailedError: new ApiErrorDetailedResponse<object?>(error.Code, error.Description, metadata),
            Error: new ApiErrorResponse(error.Code, error.Description),
            Message: error.Description,
            StatusCode: statusCode,
            ResponseTime: responseTime,
            ArriveAt: _requestArrive,
            ValueType: null,
            Count: null,
            TotalCount: null,
            UserId: _currentUser?.Id,
            IpAddress: _currentUser?.UserIP?.ToString(),
            DurationOfServiceInMilliseconds: duration.TotalMilliseconds
        );
    }

    protected IActionResult MapResult<T>(ResultOf<T> result)
    {
        return result.Match(
            onValue: (value, status) => Success(value, status),
            onError: error => ErrorsPassed(error)
        );
    }
}
