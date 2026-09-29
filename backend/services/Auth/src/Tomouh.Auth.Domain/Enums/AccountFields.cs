namespace Tomouh.Auth.Domain.Enums;

/// <summary>
/// The account fields whose visibility can be controlled by the owner.
/// Every field, including the individual name parts, can be made private.
/// </summary>
public static class AccountFields
{
    public const string ShowName = "showName";
    public const string FirstName = "firstName";
    public const string LastName = "lastName";
    public const string Email = "email";
    public const string ProfilePhotoPath = "profilePhotoPath";

    public static readonly IReadOnlyList<string> All =
    [
        ShowName,
        FirstName,
        LastName,
        Email,
        ProfilePhotoPath
    ];

    public static bool IsValid(string? field)
        => !string.IsNullOrWhiteSpace(field)
           && All.Contains(field, StringComparer.OrdinalIgnoreCase);

    public static string Normalize(string field)
        => All.First(f => f.Equals(field, StringComparison.OrdinalIgnoreCase));
}
