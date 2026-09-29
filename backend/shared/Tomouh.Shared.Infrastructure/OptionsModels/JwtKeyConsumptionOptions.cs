namespace Tomouh.Shared.Infrastructure.OptionsModels;

/// <summary>
/// Tuning knobs for the consumer side of the JWT key distribution: how long a fetched public key
/// is cached in Redis and how long an instance waits for another instance that is already
/// fetching the same key.
/// </summary>
public sealed class JwtKeyConsumptionOptions
{
    public const string SectionName = "JwtKeyConsumption";

    /// <summary>
    /// How long a public key fetched from the Auth service stays in Redis.
    /// </summary>
    public int CacheTimeToLiveInMinutes { get; set; } = 60;

    /// <summary>
    /// Expiry of the first-use lock, so a crashed instance cannot block the others forever.
    /// </summary>
    public int FetchLockTimeoutSeconds { get; set; } = 10;

    /// <summary>
    /// How long an instance waits for another instance to finish fetching the same public key
    /// before it falls back to calling the Auth service itself.
    /// </summary>
    public int FetchLockWaitMilliseconds { get; set; } = 1500;

    /// <summary>
    /// Interval between two Redis reads while waiting for another instance's fetch.
    /// </summary>
    public int FetchLockPollIntervalMilliseconds { get; set; } = 100;

    internal TimeSpan CacheTimeToLive => TimeSpan.FromMinutes(Math.Max(1, CacheTimeToLiveInMinutes));

    internal TimeSpan FetchLockTimeout => TimeSpan.FromSeconds(Math.Max(1, FetchLockTimeoutSeconds));

    internal TimeSpan FetchLockWait => TimeSpan.FromMilliseconds(Math.Max(0, FetchLockWaitMilliseconds));

    internal TimeSpan FetchLockPollInterval => TimeSpan.FromMilliseconds(Math.Max(10, FetchLockPollIntervalMilliseconds));
}
