using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using Tomouh.Shared.Kernel.Models;

namespace Tomouh.Shared.Kernel.CommonBehaviors;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred: {Message}", ex.Message);

            // Resolve the current user lazily. Injecting it here would capture an anonymous
            // instance before UseAuthentication has populated HttpContext.User.
            var currentUser = context.RequestServices.GetService(typeof(CurrentUser)) as CurrentUser;
            await HandleExceptionAsync(context, ex, currentUser, startTime);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception, CurrentUser? currentUser, DateTime startTime)
    {
        context.Response.ContentType = "application/json";

        var statusCode = exception switch
        {
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            ArgumentException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = statusCode;

        var errorCode = exception.GetType().Name;
        var errorMessage = exception.Message;


        if (statusCode == (int)HttpStatusCode.InternalServerError)
        {
            errorMessage = "An internal server error occurred.";
        }

        var errorResponse = new ApiErrorDetailedResponse<object?>(errorCode, errorMessage, null);

        var response = new ApiResponse<object?, object?>(
            IsSuccess: false,
            Data: null,
            DetailedError: errorResponse,
            Message: "Request failed due to an unhandled exception.",
            StatusCode: statusCode,
            ArriveAt: startTime,
            ResponseTime: DateTime.UtcNow,
            ValueType: null,
            Count: null,
            TotalCount: null,
            UserId: currentUser?.IsAuthenticated == true ? currentUser.Id : null,
            IpAddress: context.Connection.RemoteIpAddress?.ToString(),
            DurationOfServiceInMilliseconds: (DateTime.UtcNow - startTime).TotalMilliseconds
        );

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        var json = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }
}