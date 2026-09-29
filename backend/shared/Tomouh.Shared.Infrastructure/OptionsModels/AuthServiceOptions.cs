namespace Tomouh.Shared.Infrastructure.OptionsModels;

/// <summary>
/// Points a consuming service at the Auth service, which is the only place a public signing key
/// can be fetched from when it is not already present in Redis or the process memory.
/// </summary>
public sealed class AuthServiceOptions
{
    public const string SectionName = "AuthService";

    /// <summary>
    /// Base address of the Auth service, for example <c>https://localhost:7084</c>.
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
}
