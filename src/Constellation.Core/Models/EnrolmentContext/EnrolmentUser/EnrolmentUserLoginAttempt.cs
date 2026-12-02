namespace Constellation.Core.Models.EnrolmentContext.EnrolmentUser;

using Auth.Enums;

public sealed class EnrolmentUserLoginAttempt
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private EnrolmentUserLoginAttempt() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public EnrolmentUserLoginAttempt(
        Guid id,
        DateTime dateTime,
        LoginStatus status)
    {
        UserId = id;
        LoginDateTime = dateTime;
        Status = status;
    }

    public Guid UserId { get; private set; }
    public DateTime LoginDateTime { get; private set; }
    public LoginStatus Status { get; private set; }
}