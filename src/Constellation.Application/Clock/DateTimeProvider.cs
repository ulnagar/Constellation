namespace Constellation.Application.Clock;

using Constellation.Core.Abstractions.Clock;
using System;
using System.Globalization;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime Now => DateTime.Now;
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
    public DateOnly Yesterday => DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

    public DateOnly LastDayOfCurrentYear => new DateOnly(CurrentYear, 12, 31);

    public DateOnly FirstDayOfCurrentYear => new DateOnly(CurrentYear, 1, 1);

    public int CurrentYear => Today.Year;
    public string CurrentYearAsString => Today.ToString("yyyy", CultureInfo.InvariantCulture);

    public DateOnly GetFirstDayOfYear(int year) => new DateOnly(year, 1, 1);

    public DateOnly GetLastDayOfYear(int year) => new DateOnly(year, 12, 31);

    public TimeZoneInfo SydneyTZ => TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

    public string Format(DateTimeOffset value) =>
        TimeZoneInfo.ConvertTime(value, SydneyTZ)
            .ToString("d MMM yyyy, h:mm tt", CultureInfo.GetCultureInfo("en-AU"));
}
