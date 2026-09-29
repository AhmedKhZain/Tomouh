using Tomouh.Auth.Domain.ValueObjects;

namespace Tomouh.Auth.Contracts.Responses;

/// <summary>
/// Detailed user payload with privacy-aware fields.
/// Fields the owner has marked private are omitted unless the caller is the owner or holds
/// the User.ReadPrivates permission. Permissions are only returned to privileged callers.
/// </summary>
public class UserDetailedResult
{
    public Guid Id { get; init; }
    public string? ShowName { get; init; }
    public string? FullName { get; init; }
    public string? Email { get; init; }
    public string? ProfilePhotoPath { get; init; }
    public bool IsActive { get; init; }
    public bool IsBlocked { get; init; }
    public bool IsCommentingDisabled { get; init; }
    public DateTime CreatedAt { get; init; }
    public IReadOnlyList<string> Roles { get; init; } = [];
    public IReadOnlyList<string>? Permissions { get; init; }
    public IReadOnlyCollection<AccountMetadata> Metadata { get; init; } = [];
}
