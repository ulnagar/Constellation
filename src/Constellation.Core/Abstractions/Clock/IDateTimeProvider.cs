namespace Constellation.Core.Abstractions.Clock;

using System;

public interface IDateTimeProvider
{
    DateTime Now { get; }
    DateOnly Today { get; }
    DateOnly Yesterday { get; }
    DateOnly LastDayOfCurrentYear { get; }
    DateOnly FirstDayOfCurrentYear { get; }

    int CurrentYear { get; }
    string CurrentYearAsString { get; }

    DateOnly GetFirstDayOfYear(int year);
    DateOnly GetLastDayOfYear(int year);

    TimeZoneInfo SydneyTZ { get; }

    string Format(DateTimeOffset value);
}
