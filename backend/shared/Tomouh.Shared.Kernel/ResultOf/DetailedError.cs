using Tomouh.Shared.Kernel.Markups;

namespace Tomouh.Shared.Kernel.ResultOf;

/// <summary>
/// Represents an <see cref="Error"/> enriched with strongly typed metadata of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the metadata payload attached to the error.</typeparam>
public record DetailedError<T> : Error, IHasMetadata<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DetailedError{T}"/> record.
    /// </summary>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <param name="type">The semantic classification of the error.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    internal DetailedError(string code, string description, ErrorType type, T metadata)
        : base(code, description, type)
    {
        Metadata = metadata;
    }

    /// <summary>
    /// Gets the strongly typed metadata payload associated with the error.
    /// </summary>
    public T Metadata { get; } = default!;

    /// <summary>
    /// Creates a detailed failure error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Failure"/>.</returns>
    public static DetailedError<T> Failure(
        T metadata,
        string code = "General.Failure",
        string description = "A failure has occurred.") =>
            new(code, description, ErrorType.Failure, metadata);

    /// <summary>
    /// Creates a detailed failure error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Failure"/>.</returns>
    public static DetailedError<T> Failure(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.Failure, metadata);

    /// <summary>
    /// Creates a detailed unexpected error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Unexpected"/>.</returns>
    public static DetailedError<T> Unexpected(
        T metadata,
        string code = "General.Unexpected",
        string description = "An unexpected error has occurred.") =>
            new(code, description, ErrorType.Unexpected, metadata);

    /// <summary>
    /// Creates a detailed unexpected error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Unexpected"/>.</returns>
    public static DetailedError<T> Unexpected(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.Unexpected, metadata);

    /// <summary>
    /// Creates a detailed validation error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Validation"/>.</returns>
    public static DetailedError<T> Validation(
        T metadata,
        string code = "General.Validation",
        string description = "A validation error has occurred.") =>
            new(code, description, ErrorType.Validation, metadata);

    /// <summary>
    /// Creates a detailed validation error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Validation"/>.</returns>
    public static DetailedError<T> Validation(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.Validation, metadata);

    /// <summary>
    /// Creates a detailed conflict error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Conflict"/>.</returns>
    public static DetailedError<T> Conflict(
        T metadata,
        string code = "General.Conflict",
        string description = "A conflict error has occurred.") =>
            new(code, description, ErrorType.Conflict, metadata);

    /// <summary>
    /// Creates a detailed conflict error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Conflict"/>.</returns>
    public static DetailedError<T> Conflict(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.Conflict, metadata);

    /// <summary>
    /// Creates a detailed not-found error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.NotFound"/>.</returns>
    public static DetailedError<T> NotFound(
        T metadata,
        string code = "General.NotFound",
        string description = "A 'Not Found' error has occurred.") =>
            new(code, description, ErrorType.NotFound, metadata);

    /// <summary>
    /// Creates a detailed not-found error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.NotFound"/>.</returns>
    public static DetailedError<T> NotFound(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.NotFound, metadata);

    /// <summary>
    /// Creates a detailed unauthorized error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Unauthorized"/>.</returns>
    public static DetailedError<T> Unauthorized(
        T metadata,
        string code = "General.Unauthorized",
        string description = "An 'Unauthorized' error has occurred.") =>
            new(code, description, ErrorType.Unauthorized, metadata);

    /// <summary>
    /// Creates a detailed unauthorized error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Unauthorized"/>.</returns>
    public static DetailedError<T> Unauthorized(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.Unauthorized, metadata);

    /// <summary>
    /// Creates a detailed forbidden error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Forbidden"/>.</returns>
    public static DetailedError<T> Forbidden(
        T metadata,
        string code = "General.Forbidden",
        string description = "A 'Forbidden' error has occurred.") =>
            new(code, description, ErrorType.Forbidden, metadata);

    /// <summary>
    /// Creates a detailed forbidden error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.Forbidden"/>.</returns>
    public static DetailedError<T> Forbidden(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.Forbidden, metadata);

    /// <summary>
    /// Creates a detailed domain error with the specified metadata.
    /// </summary>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.DomainError"/>.</returns>
    public static DetailedError<T> DomainFailure(
        T metadata,
        string code = "Domain.Failure",
        string description = "A 'Failure' error has occurred.") =>
            new(code, description, ErrorType.DomainError, metadata);

    /// <summary>
    /// Creates a detailed domain error from an existing <see cref="Error"/> and metadata payload.
    /// </summary>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with <see cref="ErrorType.DomainError"/>.</returns>
    public static DetailedError<T> DomainFailure(
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, ErrorType.DomainError, metadata);

    /// <summary>
    /// Creates a detailed custom error with a caller-defined numeric type and metadata payload.
    /// </summary>
    /// <param name="type">The custom error type value cast to <see cref="ErrorType"/>.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">The unique error identifier code.</param>
    /// <param name="description">The human-readable error description.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with the specified custom type.</returns>
    public static DetailedError<T> Custom(
        int type,
        T metadata,
        string code,
        string description) =>
            new(code, description, (ErrorType)type, metadata);

    /// <summary>
    /// Creates a detailed custom error from an existing <see cref="Error"/>, custom type, and metadata payload.
    /// </summary>
    /// <param name="type">The custom error type value cast to <see cref="ErrorType"/>.</param>
    /// <param name="error">The source error used as a fallback for code and description.</param>
    /// <param name="metadata">The metadata payload associated with the error.</param>
    /// <param name="code">Optional override for the error code; falls back to <paramref name="error"/>.<see cref="Error.Code"/>.</param>
    /// <param name="description">Optional override for the error description; falls back to <paramref name="error"/>.<see cref="Error.Description"/>.</param>
    /// <returns>A <see cref="DetailedError{T}"/> instance with the specified custom type.</returns>
    public static DetailedError<T> Custom(
        int type,
        Error error,
        T metadata,
        string? code = null,
        string? description = null) =>
            new(code ?? error.Code, description ?? error.Description, (ErrorType)type, metadata);
}