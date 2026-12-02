#nullable enable
namespace Constellation.Core.Models.Attendance;

using Timetables.Enums;

public sealed class AttendancePlanSciencePracLesson
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private AttendancePlanSciencePracLesson() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    
    internal AttendancePlanSciencePracLesson(
        PeriodWeek week,
        PeriodDay day,
        string period)
    {
        Week = week;
        Day = day;
        Period = period;
    }

    public PeriodWeek Week { get; private set; }
    public PeriodDay Day { get; private set; }
    public string Period { get; private set; }
}