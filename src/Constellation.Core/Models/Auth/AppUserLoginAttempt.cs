namespace Constellation.Core.Models.Auth;

using Enums;

public sealed class AppUserLoginAttempt
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private AppUserLoginAttempt() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public AppUserLoginAttempt(
        Guid id,
        DateTime dateTime,
        LoginStatus status)
    {
        AppUserId = id;
        LoginDateTime = dateTime;
        Status = status;
    }

    public Guid AppUserId { get; private set; }
    public DateTime LoginDateTime { get; private set; }
    public LoginStatus Status { get; private set; }
}