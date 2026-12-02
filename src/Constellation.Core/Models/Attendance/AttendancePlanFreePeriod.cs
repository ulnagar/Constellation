#nullable enable
namespace Constellation.Core.Models.Attendance;

using Timetables.Enums;

public sealed class AttendancePlanFreePeriod
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private AttendancePlanFreePeriod() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    internal AttendancePlanFreePeriod(
        PeriodWeek week,
        PeriodDay day,
        string period,
        double minutes,
        string activity)
    {
        Week = week;
        Day = day;
        Period = period;
        Minutes = minutes;
        Activity = activity;
    }

    public PeriodWeek Week { get; set; }
    public PeriodDay Day { get; set; }
    public string Period { get; set; }
    public double Minutes { get; set; }
    public string Activity { get; set; }
}