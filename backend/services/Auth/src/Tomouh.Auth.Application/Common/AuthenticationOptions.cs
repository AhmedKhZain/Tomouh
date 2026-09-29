namespace Tomouh.Auth.Application.Common;

/// <summary>
/// Runtime configuration for the authentication cookies and the optimistic user cache.
/// The defaults preserve the historical values, so a service that does not configure the
/// section keeps its previous behaviour.
/// </summary>
public sealed class AuthenticationOptions
{
    public const string SectionName = "AuthenticationOptions";

    /// <summary>
    /// Name of the refresh token cookie.
    /// </summary>
    public string RefreshTokenCookieName { get; set; } = "refresh_token";

    /// <summary>
    /// Lifetime of the refresh token cookie in days.
    /// </summary>
    public int RefreshTokenExpirationInDays { get; set; } = 8;

    /// <summary>
    /// Prefix of the cache entry written while a login is being processed.
    /// </summary>
    public string UserOptimisticLoadingCachePrefix { get; set; } = "UserOptimisticLoading:";

    /// <summary>
    /// Lifetime of the optimistic user cache entry in minutes.
    /// </summary>
    public int UserOptimisticLoadingCacheExpirationInMinutes { get; set; } = 10;

    public TimeSpan RefreshTokenExpiration => TimeSpan.FromDays(Math.Max(1, RefreshTokenExpirationInDays));

    public TimeSpan UserOptimisticLoadingCacheExpiration =>
        TimeSpan.FromMinutes(Math.Max(1, UserOptimisticLoadingCacheExpirationInMinutes));
}
