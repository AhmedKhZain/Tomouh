namespace Tomouh.Shared.Kernel.ResultOf;

/// <summary>
/// Represents a structured error descriptor within the result pattern.
/// </summary>
public record Error
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Error"/> record.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <param name="type">The semantic classification of the error.</param>
    protected Error(string code, string description, ErrorType type)
    {
        Code = code;
        Description = description;
        Type = type;
        NumericType = (int)type;
    }

    /// <summary>
    /// Gets the unique error identifier code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the human-readable error description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the semantic classification of the error.
    /// </summary>
    public ErrorType Type { get; }

    /// <summary>
    /// Gets the integer representation of <see cref="Type"/>.
    /// </summary>
    public int NumericType { get; }

    /// <summary>
    /// Creates a standard failure error.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.Failure"/>.</returns>
    public static Error Failure(
        string code = "General.Failure",
        string description = "A failure has occurred.") =>
            new(code, description, ErrorType.Failure);

    /// <summary>
    /// Creates a detailed failure error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Failure"/>.</returns>
    public static Error DetailedFailure<T>(
        T metadata,
        string code = "General.Failure",
        string description = "A failure has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.Failure, metadata);

    /// <summary>
    /// Creates a detailed failure error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Failure"/>.</returns>
    public static Error DetailedFailure<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.Failure, metadata);

    /// <summary>
    /// Creates an unexpected system error.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.Unexpected"/>.</returns>
    public static Error Unexpected(
        string code = "General.Unexpected",
        string description = "An unexpected error has occurred.") =>
            new(code, description, ErrorType.Unexpected);

    /// <summary>
    /// Creates a detailed unexpected error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Unexpected"/>.</returns>
    public static Error DetailedUnexpected<T>(
        T metadata,
        string code = "General.Unexpected",
        string description = "An unexpected error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.Unexpected, metadata);

    /// <summary>
    /// Creates a detailed unexpected error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Unexpected"/>.</returns>
    public static Error DetailedUnexpected<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.Unexpected, metadata);

    /// <summary>
    /// Creates a validation error.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.Validation"/>.</returns>
    public static Error Validation(
        string code = "General.Validation",
        string description = "A validation error has occurred.") =>
            new(code, description, ErrorType.Validation);

    /// <summary>
    /// Creates a detailed validation error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Validation"/>.</returns>
    public static Error DetailedValidation<T>(
        T metadata,
        string code = "General.Validation",
        string description = "A validation error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.Validation, metadata);

    /// <summary>
    /// Creates a detailed validation error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Validation"/>.</returns>
    public static Error DetailedValidation<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.Validation, metadata);

    /// <summary>
    /// Creates a conflict error indicating a state collision with an existing resource.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.Conflict"/>.</returns>
    public static Error Conflict(
        string code = "General.Conflict",
        string description = "A conflict error has occurred.") =>
            new(code, description, ErrorType.Conflict);

    /// <summary>
    /// Creates a detailed conflict error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Conflict"/>.</returns>
    public static Error DetailedConflict<T>(
        T metadata,
        string code = "General.Conflict",
        string description = "A conflict error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.Conflict, metadata);

    /// <summary>
    /// Creates a detailed conflict error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Conflict"/>.</returns>
    public static Error DetailedConflict<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.Conflict, metadata);

    /// <summary>
    /// Creates a not-found error for a missing resource.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.NotFound"/>.</returns>
    public static Error NotFound(
        string code = "General.NotFound",
        string description = "A 'Not Found' error has occurred.") =>
            new(code, description, ErrorType.NotFound);

    /// <summary>
    /// Creates a detailed not-found error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.NotFound"/>.</returns>
    public static Error DetailedNotFound<T>(
        T metadata,
        string code = "General.NotFound",
        string description = "A 'Not Found' error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.NotFound, metadata);

    /// <summary>
    /// Creates a detailed not-found error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.NotFound"/>.</returns>
    public static Error DetailedNotFound<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.NotFound, metadata);

    /// <summary>
    /// Creates an unauthorized error indicating missing or invalid authentication credentials.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.Unauthorized"/>.</returns>
    public static Error Unauthorized(
        string code = "General.Unauthorized",
        string description = "An 'Unauthorized' error has occurred.") =>
            new(code, description, ErrorType.Unauthorized);

    /// <summary>
    /// Creates a detailed unauthorized error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Unauthorized"/>.</returns>
    public static Error DetailedUnauthorized<T>(
        T metadata,
        string code = "General.Unauthorized",
        string description = "An 'Unauthorized' error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.Unauthorized, metadata);

    /// <summary>
    /// Creates a detailed unauthorized error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Unauthorized"/>.</returns>
    public static Error DetailedUnauthorized<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.Unauthorized, metadata);

    /// <summary>
    /// Creates a forbidden error indicating insufficient permissions for the requested operation.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.Forbidden"/>.</returns>
    public static Error Forbidden(
        string code = "General.Forbidden",
        string description = "A 'Forbidden' error has occurred.") =>
            new(code, description, ErrorType.Forbidden);

    /// <summary>
    /// Creates a detailed forbidden error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Forbidden"/>.</returns>
    public static Error DetailedForbidden<T>(
        T metadata,
        string code = "General.Forbidden",
        string description = "A 'Forbidden' error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.Forbidden, metadata);

    /// <summary>
    /// Creates a detailed forbidden error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.Forbidden"/>.</returns>
    public static Error DetailedForbidden<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.Forbidden, metadata);

    /// <summary>
    /// Creates a domain rule violation error.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with <see cref="ErrorType.DomainError"/>.</returns>
    public static Error DomainFailure(
        string code = "Domain.Failure",
        string description = "A 'Failure' error has occurred.") =>
            new(code, description, ErrorType.DomainError);

    /// <summary>
    /// Creates a detailed domain error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.DomainError"/>.</returns>
    public static Error DetailedDomainFailure<T>(
        T metadata,
        string code = "Domain.Failure",
        string description = "A 'Failure' error has occurred.") =>
            new DetailedError<T>(code, description, ErrorType.DomainError, metadata);

    /// <summary>
    /// Creates a detailed domain error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with <see cref="ErrorType.DomainError"/>.</returns>
    public static Error DetailedDomainFailure<T>(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, ErrorType.DomainError, metadata);

    /// <summary>
    /// Creates a custom error with a caller-defined numeric type.
    /// </summary>
    /// <param name="type">The custom error type value cast to <see cref="ErrorType"/>.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>An <see cref="Error"/> instance with the specified custom type.</returns>
    public static Error Custom(
        int type,
        string code,
        string description) =>
            new(code, description, (ErrorType)type);

    /// <summary>
    /// Creates a detailed custom error carrying structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="type">The custom error type value cast to <see cref="ErrorType"/>.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with the specified custom type.</returns>
    public static Error DetailedCustom<T>(
        int type,
        T metadata,
        string code,
        string description) =>
            new DetailedError<T>(code, description, (ErrorType)type, metadata);

    /// <summary>
    /// Creates a detailed custom error from an existing <see cref="Error"/> and structured metadata.
    /// </summary>
    /// <typeparam name="T">The type of the attached metadata payload.</typeparam>
    /// <param name="type">The custom error type value cast to <see cref="ErrorType"/>.</param>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance typed as <see cref="Error"/> with the specified custom type.</returns>
    public static Error DetailedCustom<T>(
        int type,
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new DetailedError<T>(code ?? error.Code, description ?? error.Description, (ErrorType)type, metadata);

    /// <summary>
    /// Converts the current error into a failed <see cref="ResultOf{T}"/> instance.
    /// </summary>
    /// <typeparam name="T">The expected success payload type of the resulting <see cref="ResultOf{T}"/>.</typeparam>
    /// <returns>A failed <see cref="ResultOf{T}"/> containing this error.</returns>
    public ResultOf<T> AsError<T>()
    {
        return ResultOf<T>.FromError(this);
    }

    /// <summary>
    /// Converts the current error into a failed <see cref="IResultOf{T}"/> instance.
    /// </summary>
    /// <typeparam name="T">The expected success payload type of the resulting <see cref="IResultOf{T}"/>.</typeparam>
    /// <returns>A failed <see cref="IResultOf{T}"/> containing this error.</returns>
    public IResultOf<T> AsAbstractError<T>()
    {
        return ResultOf<T>.FromError(this);
    }
}