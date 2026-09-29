namespace Tomouh.Auth.Contracts.Requests;

public class SetFieldVisibilityRequest
{
    /// <summary>
    /// One of: showName, firstName, lastName, email, profilePhotoPath.
    /// </summary>
    public string Field { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
}
