using Tomouh.Auth.Domain.ValueObjects;

namespace Tomouh.Auth.Contracts.Responses;

/// <summary>
/// Basic public information about a user, used for list views.
/// Fields are null when the owner has marked them private and the caller may not read private data.
/// </summary>
public class UserPublicResult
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
    public IReadOnlySet<AccountMetadata> Metadata { get; init; } = new HashSet<AccountMetadata>();
    public IReadOnlyList<string> Roles { get; init; } = [];
}
