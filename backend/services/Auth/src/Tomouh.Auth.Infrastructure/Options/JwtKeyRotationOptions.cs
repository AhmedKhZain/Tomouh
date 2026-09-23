namespace Tomouh.Auth.Infrastructure.Options;

public class JwtKeyRotationOptions
{
    public const string SectionName = "JwtKeyRotation";

    public bool Enabled { get; set; } = true;
    public int CheckIntervalInMinutes { get; set; } = 60;
    public int KeyLifetimeInDays { get; set; } = 14;
    public int RotationGracePeriodInDays { get; set; } = 1;
    public int LockTimeoutInSeconds { get; set; } = 60;
    public string LockKey { get; set; } = "auth:jwt-keys:rotation-lock";
}