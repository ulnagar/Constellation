namespace Constellation.Core.Models.WorkFlow;

using Identifiers;

public sealed class InterviewAttendee
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private InterviewAttendee() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public InterviewAttendeeId Id { get; private set; } = new();
    public ActionId ActionId { get; private set; }
    public string Name { get; private set; }
    public string Notes { get; private set; }

    public static InterviewAttendee Create(
        ActionId actionId,
        string name,
        string notes)
    {
        InterviewAttendee attendee = new()
        {
            ActionId = actionId,
            Name = name,
            Notes = notes
        };

        return attendee;
    }
}