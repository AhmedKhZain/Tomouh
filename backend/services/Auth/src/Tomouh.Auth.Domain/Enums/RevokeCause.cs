namespace Tomouh.Auth.Domain.Enums;

public enum TokenRevokeCause
{
    NotDetermine = 1,
    UserNotMatch = 2,
    Expired = 3,
    Used = 4,
    ReuseDetected = 5,
    Replaced = 6

}
