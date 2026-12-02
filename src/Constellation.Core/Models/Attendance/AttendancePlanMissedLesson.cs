#nullable enable
namespace Constellation.Core.Models.Attendance;

public sealed class AttendancePlanMissedLesson
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private AttendancePlanMissedLesson() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    internal AttendancePlanMissedLesson(
        string subject,
        double totalMinutes,
        double minutesMissed)
    {
        Subject = subject;
        TotalMinutesPerCycle = totalMinutes;
        MinutesMissedPerCycle = minutesMissed;
    }

    public string Subject { get; private set; }
    public double TotalMinutesPerCycle { get; private set; }
    public double MinutesMissedPerCycle { get; private set; }
    public double PercentMissed => MinutesMissedPerCycle / TotalMinutesPerCycle;
}