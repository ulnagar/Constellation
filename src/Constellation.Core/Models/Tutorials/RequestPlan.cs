#nullable enable
namespace Constellation.Core.Models.Tutorials;

using Identifiers;
using StaffMembers.Identifiers;
using System;
using System.Collections.Generic;
using Timetables.Identifiers;
using ValueObjects;

public sealed class RequestPlan
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private RequestPlan() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public RequestPlan(
        TutorialName name,
        ICollection<(PeriodId PeriodId, StaffId StaffId)> periods,
        DateOnly startDate)
    {
        Name = name;
        Periods = [.. periods];
        StartDate = startDate;
    }

    public TutorialId TutorialId { get; private set; } = TutorialId.Empty;
    public TutorialName Name { get; private set; }
    public List<(PeriodId PeriodId, StaffId StaffId)> Periods { get; private set; } = [];
    public DateOnly StartDate { get; private set; }

    public void Update(
        TutorialId tutorialId)
    {
        TutorialId = tutorialId;
    }
}